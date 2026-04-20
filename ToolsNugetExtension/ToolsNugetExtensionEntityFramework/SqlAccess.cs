using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using Tools;
using Tools.Enums;

namespace ToolsNugetExtensionEntityFramework
{
    public class SqlAccess : IDisposable
    {
        private static readonly Dictionary<Type, SqlDbType> SqlDbTypeByParameterType;

        private readonly DbContext Context;
        protected readonly SqlConnection sqlConnection;
        private readonly Stack<SqlTransaction> transactions;

        static SqlAccess()
        {
            SqlDbTypeByParameterType = new Dictionary<Type, SqlDbType>()
            {
                {typeof(System.Int64), SqlDbType.BigInt },
                {typeof(System.Byte[]), SqlDbType.Binary },
                {typeof(System.Boolean), SqlDbType.Bit },
                //{typeof(System.String), SqlDbType.Char },
                {typeof(System.DateTime), SqlDbType.DateTime },
                {typeof(System.Decimal), SqlDbType.Decimal },
                {typeof(System.Double), SqlDbType.Float },
                //{typeof(System.Byte[]), SqlDbType.Image },
                {typeof(System.Int32), SqlDbType.Int },
                //{typeof(System.Decimal), SqlDbType.Money },
                //{typeof(System.String), SqlDbType.NChar },
                //{typeof(System.String), SqlDbType.NText },
                {typeof(System.String), SqlDbType.NVarChar },
                {typeof(System.Single), SqlDbType.Real },
                {typeof(System.Guid), SqlDbType.UniqueIdentifier },
                //{typeof(System.DateTime), SqlDbType.SmallDateTime },
                {typeof(System.Int16), SqlDbType.SmallInt },
                //{typeof(System.Decimal), SqlDbType.SmallMoney },
                //{typeof(System.String), SqlDbType.Text },
                //{typeof(System.Byte[]), SqlDbType.Timestamp },
                {typeof(System.Byte), SqlDbType.TinyInt },
                //{typeof(System.Byte[]), SqlDbType.VarBinary },
                //{typeof(System.String), SqlDbType.VarChar },
                {typeof(System.Object), SqlDbType.Variant },
                //{, SqlDbType.Xml },
                //{, SqlDbType.Udt },
                //{, SqlDbType.Structured },
                //{, SqlDbType.Date },
                //{, SqlDbType.Time },
                //{, SqlDbType.DateTime2 },
                //{, SqlDbType.DateTimeOffset },
            };
        }

        public SqlAccess(DbContext context)
        {
            Context = context;
            sqlConnection = (SqlConnection)Context.Database.Connection;
            sqlConnection.Open();

            transactions = new Stack<SqlTransaction>();
            //transactions = new Stack<TransactionScope>();
        }

        protected virtual void Dispose(bool disposing)
        {
            sqlConnection.Close();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public void BeginTransaction()
        {
            //TODO jeżeli więcej niż 1 to błąd

            SqlTransaction transaction = sqlConnection.BeginTransaction();
            transactions.Push(transaction);
            Context.Database.UseTransaction(transaction);

            //sqlConnection.Close();
            //transactions.Push(new TransactionScope());
            //    sqlConnection.Open();
        }

        public void CommitTransaction()
        {
            SqlTransaction transaction = transactions.Pop();
            //TransactionScope transaction = transactions.Pop();
            transaction.Commit();

            //transaction.Complete();
            //transaction.Dispose();
        }

        public void AbortTransaction()
        {
            SqlTransaction transaction = transactions.Pop();
            //TransactionScope transaction = transactions.Pop();
            transaction.Rollback();
            //transaction.Dispose();
        }

        protected static string ParamName(int paramNumber)
        {
            return $"@Param{paramNumber}";
        }

        protected void TurnIdentityInsert(string tableName, OnOff onOff)
        {
            CreateSqlCommand($"SET IDENTITY_INSERT [dbo].[{tableName}] {(onOff == OnOff.On ? "ON" : "OFF")}").ExecuteNonQuery();
        }

        public int GetLastId(string tableName)
        {
            object lastId = CreateSqlCommand($"SELECT MAX([Id]) FROM [dbo].[{tableName}]").ExecuteScalar();
            return lastId == DBNull.Value ? 0 : (int)lastId;
        }

        private (bool found, Dictionary<string, object> columnValues) GetRowData(SqlDataReader reader, IEnumerable<string> columnNames)
        {
            bool found = reader.Read();
            Dictionary<string, object> result = new Dictionary<string, object>();
            if (found)
            {
                for (int i = 0; i < columnNames.Count(); i++)
                    result[columnNames.ElementAt(i)] = reader[columnNames.ElementAt(i)];
            }
            reader.Close();

            return (found, result);
        }

        public (bool found, Dictionary<string, object> columnValues) GetRowData(string tableName, IEnumerable<string> selectFieldsNames, (string fieldName, bool canBeNull, object value)[] parameters)
        {
            return GetRowData(SelectCommand(tableName, selectFieldsNames, parameters).ExecuteReader(), selectFieldsNames);
        }

        private SqlCommand SelectCommand(string tableName, IEnumerable<string> selectFieldsNames, (string fieldName, bool canBeNull, object value)[] parameters)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append("SELECT TOP 1 ");
            if (selectFieldsNames.Count() == 0)
                commandText.Append("*");
            else
                commandText.Append(String.Join(", ", selectFieldsNames.Select(fn => "[" + fn + "]")));
            commandText.Append($" FROM [dbo].[{tableName}]");
            if (selectFieldsNames.Count() != 0)
            {
                commandText.Append(" WHERE");
                for (int i = 0; i < parameters.Length; i++)
                {
                    commandText.Append($"{(i == 0 ? "" : " AND")} ([{parameters[i].fieldName}] = {ParamName(i)}{(parameters[i].canBeNull ? $" OR ({ParamName(i)} IS NULL and [{parameters[i].fieldName}] IS NULL)" : "")})");
                }
            }

            SqlCommand command = CreateSqlCommand(commandText.ToString());
            for (int i = 0; i < parameters.Length; i++)
                command.Parameters.AddWithValue(ParamName(i), parameters[i].value ?? DBNull.Value);

            return command;
        }

        public T Insert<T>(object entity, bool customKey = false)
        {
            IEnumerable<PropertyInfo> fields = entity.GetType().GetProperties().Where(p => !p.GetGetMethod().IsVirtual && p.SetMethod != null && (!p.HasDefinedAttribute(typeof(KeyAttribute), true) || customKey));

            bool turnIdentityInsert = customKey;
            if (turnIdentityInsert)
            {
                if (fields.Single(p => p.HasDefinedAttribute(typeof(KeyAttribute), true)).PropertyType != typeof(int))
                    turnIdentityInsert = false;
            }

            return ExecuteInsertCommand<T>(entity.GetType().Name, fields.Select(f => (f.Name, f.GetValue(entity, null))), turnIdentityInsert);
        }

        public int Insert(EntityBase entity)
        {
            IEnumerable<PropertyInfo> fields = entity.GetType().GetProperties().Where(p => !p.GetGetMethod().IsVirtual && p.Name != nameof(EntityBase.Id));

            return ExecuteInsertCommand<int>(entity.GetType().Name, fields.Select(f => (f.Name, f.GetValue(entity, null))), false);
        }

        public T ExecuteInsertCommand<T>(string tableName, IEnumerable<(string fieldName, object value)> parameters, bool turnIdentityInsert = false, bool returnIdentity = true)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append($"INSERT INTO [dbo].[{tableName}]");
            if (parameters.Count() != 0)
            {
                commandText.Append($" (");
                commandText.Append(String.Join(", ", parameters.Select(p => p.fieldName)));
                commandText.Append($") Values (");
                int paramNumber = 0;
                commandText.Append(String.Join(", ", parameters.Select(p => ParamName(paramNumber++))));
                commandText.Append($")");
            }
            else
                commandText.Append($" Default Values");

            if (returnIdentity)
                commandText.Append($" SET @id = SCOPE_IDENTITY()");

            SqlCommand command = CreateSqlCommand(commandText.ToString());
            for (int i = 0; i < parameters.Count(); i++)
            {
                //if (parameters.ElementAt(i).fieldName== "CityId" )
                //{
                //    SqlParameter parameter = command.Parameters.Add(ParamName(i), SqlDbType.VarChar, 450);
                //    parameter.Value = parameters.ElementAt(i).value;
                //}
                //else
                {
                    command.Parameters.AddWithValue(ParamName(i), parameters.ElementAt(i).value ?? DBNull.Value);
                }
            }

            SqlParameter paramId = null;
            if (returnIdentity)
            {
                paramId = new SqlParameter("@id", SqlDbTypeByParameterType[typeof(T)])
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(paramId);
            }

            if (turnIdentityInsert)
                TurnIdentityInsert(tableName, OnOff.On);
            command.ExecuteNonQuery();
            if (turnIdentityInsert)
                TurnIdentityInsert(tableName, OnOff.Off);

            return returnIdentity ? (T)paramId.Value : default;
        }

        //TODO update bulk

        public void ExecuteUpdateCommand(string tableName, IEnumerable<(string fieldName, object value)> filters, IEnumerable<(string fieldName, object value)> parameters)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append($"UPDATE [dbo].[{tableName}] SET ");
            int paramNumber = 0;
            commandText.Append(String.Join(", ", parameters.Select(p => $"{p.fieldName} = {ParamName(paramNumber++)}")));
            commandText.Append($" WHERE ");
            commandText.Append(String.Join(" AND ", filters.Select(f => $"{f.fieldName} = {ParamName(paramNumber++)}")));

            SqlCommand command = CreateSqlCommand(commandText.ToString());
            for (int i = 0; i < parameters.Count(); i++)
                command.Parameters.AddWithValue(ParamName(i), parameters.ElementAt(i).value ?? DBNull.Value);
            for (int i = 0; i < filters.Count(); i++)
                command.Parameters.AddWithValue(ParamName(i + parameters.Count()), filters.ElementAt(i).value ?? DBNull.Value);

            command.ExecuteNonQuery();
        }

        private SqlCommand CreateSqlCommand(string text)
        {
            SqlCommand command = new SqlCommand(text, sqlConnection);
            if (transactions.Count != 0)
            {
                //sqlConnection.Open();
                command.Transaction = transactions.Peek();
            }
            return command;
        }
    }
}
