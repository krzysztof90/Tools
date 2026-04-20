using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Tools;

namespace ToolsNugetExtensionNewtonsoft.Json
{
    public static class JsonExtension
    {
        private static T GetValue<T>(JToken jToken)
        {
            if (jToken is JArray)
                return default;
            return jToken.Value<T>();
        }

        public static int GetInt(this JToken jToken)
        {
            return GetValue<int>(jToken);
        }
        public static string GetString(this JToken jToken)
        {
            return GetValue<string>(jToken);
        }
        public static long GetLong(this JToken jToken)
        {
            return GetValue<long>(jToken);
        }
        public static double GetDouble(this JToken jToken)
        {
            return GetValue<double>(jToken);
        }
        public static bool GetBool(this JToken jToken)
        {
            return GetValue<bool>(jToken);
        }

        public static JArray GetArray(this JToken jToken)
        {
            return (JArray)jToken;
        }

        public static string GetFieldTokenName(PropertyInfo field)
        {
            DataMemberAttribute dataMemberAttribute = AttributeOperations.GetFieldAttribute<DataMemberAttribute>(field);
            return dataMemberAttribute?.Name ?? field.Name;
        }

        public static void FillFields(object objectValue, JToken data, JsonSerializer serializer = null)
        {
            if (objectValue != null)
            {
                IEnumerable<PropertyInfo> fields = objectValue.GetType().GetProperties().Where(p => !p.GetGetMethod().IsVirtual && p.SetMethod != null);
                foreach (PropertyInfo field in fields)
                {
                    object value = null;
                    string tokenName = GetFieldTokenName(field);
                    if (data != null
                            && !(data is JValue) //empty
                            && !(data is JArray array &&
                            (array.Children().Count() == 0
                            || array.Children().First() is JValue)
                            ))
                    {
                        JToken token = data[tokenName];
                        if (token != null)
                        {
                            value = GetTokenValue(field.PropertyType, field, token, data, serializer);
                            field.SetValue(objectValue, value);
                        }
                    }
                }
            }
        }

        public static object GetTokenValue(Type type, PropertyInfo field, JToken token, JToken rootToken, JsonSerializer serializer = null)
        {
            if (field != null)
            {
                JsonConverterAttribute jsonConverterAttribute = AttributeOperations.GetFieldAttribute<JsonConverterAttribute>(field);
                if (jsonConverterAttribute != null)
                {
                    JsonConverter converter = (JsonConverter)Activator.CreateInstance(jsonConverterAttribute.ConverterType);

                    //rootToken.CreateReader()
                    JsonReader reader = token.CreateReader();
                    reader.Read();
                    return converter.ReadJson(reader, type, null, serializer);
                }
            }

            Type underlyingTypeOfNullable = Nullable.GetUnderlyingType(type);
            Type mainType = underlyingTypeOfNullable ?? type;

            try
            {
                if (mainType == typeof(byte))
                    throw new NotImplementedException();
                else if (mainType == typeof(sbyte))
                    throw new NotImplementedException();
                else if (mainType == typeof(short))
                    throw new NotImplementedException();
                else if (mainType == typeof(ushort))
                    throw new NotImplementedException();
                else if (mainType == typeof(int))
                    return token.GetInt();
                else if (mainType == typeof(uint))
                    throw new NotImplementedException();
                else if (mainType == typeof(long))
                    return token.GetLong();
                else if (mainType == typeof(ulong))
                    throw new NotImplementedException();
                else if (mainType == typeof(float))
                    throw new NotImplementedException();
                else if (mainType == typeof(double))
                    return token.GetDouble();
                else if (mainType == typeof(decimal))
                    throw new NotImplementedException();
                else if (mainType == typeof(char))
                    throw new NotImplementedException();
                else if (mainType == typeof(bool))
                    return token.GetBool();
                else if (mainType == typeof(string))
                    return token.GetString();
                else if (mainType == typeof(DateTime))
                    throw new NotImplementedException();
            }
            catch (FormatException)
            {
                if (underlyingTypeOfNullable != null)
                    return null;
                else
                    throw;
            }

            object value = null;

            if (!type.IsGenericType)
            {
                if (!type.IsAbstract)
                {
                    value = Activator.CreateInstance(type);
                    FillFields(value, token, serializer);
                }
            }
            else
            {
                if (field != null && AttributeOperations.GetFieldAttribute<DynamicListAttribute>(field) != null)
                {
                    if (type.IsGenericType)
                    {
                        Type listType = type.GetGenericArguments().Single();
                        if (listType.IsGenericType)
                        {
                            Type[] listGenericTypes = listType.GetGenericArguments();
                            if (listGenericTypes.Count() == 2)
                            {
                                if (listGenericTypes[0] == typeof(string))
                                {
                                    System.Collections.IList list = (System.Collections.IList)Activator.CreateInstance(type);

                                    FieldInfo[] fieldInfoArray = listType.GetFields();

                                    JArray dataArray = token.GetArray();
                                    foreach (JToken element in dataArray)
                                    {
                                        string key = element.GetString();
                                        object elementValue = GetTokenValue(listGenericTypes[1], null, rootToken[key], rootToken, serializer);

                                        object[] values = new object[] { key, elementValue };
                                        Type[] typeArguments = fieldInfoArray.Select(fieldInfo => fieldInfo.FieldType).ToArray();
                                        object tuple = typeof(ValueTuple).GetMethods()
                                            .FirstOrDefault(method => method.Name == "Create" && method.GetParameters().Length == typeArguments.Length)
                                            ?.MakeGenericMethod(typeArguments)
                                            ?.Invoke(null, values);

                                        list.Add(tuple);
                                    }
                                    value = list;
                                }
                            }
                        }
                    }
                }
                else if (field != null && AttributeOperations.GetFieldAttribute<DynamicDictionaryAttribute>(field) != null)
                {
                    if (type.IsGenericType)
                    {
                        Type[] dictionaryGenericTypes = type.GetGenericArguments();
                        if (dictionaryGenericTypes.Count() == 2)
                        {
                            if (dictionaryGenericTypes[0] == typeof(string))
                            {
                                System.Collections.IDictionary dictionary = (System.Collections.IDictionary)Activator.CreateInstance(type);

                                if (token != null)
                                {
                                    foreach (JToken element in token)
                                    {
                                        if (!(element is JObject) && !(element is JValue))
                                        {
                                            JProperty elementProperty = element.ToObject<JProperty>();
                                            object elementValue = GetTokenValue(dictionaryGenericTypes[1], null, elementProperty.Value, rootToken, serializer);
                                            dictionary.Add(elementProperty.Name, elementValue);
                                        }
                                    }
                                }
                                value = dictionary;
                            }
                        }
                    }
                }
                //else if (AttributeOperations.GetFieldAttribute<StandardListAttribute>(field) != null)
                //{
                //    if (type.IsGenericType)
                //    {
                //        Type listType = type.GetGenericArguments().Single();
                //        System.Collections.IList list = (System.Collections.IList)Activator.CreateInstance(type);

                //        if (token is JArray)
                //        {
                //            JArray dataArray = token.GetArray();
                //            foreach (JToken element in dataArray)
                //            {
                //                object elementValue = GetSimpleValue(listType,null,  element, rootToken);
                //                list.Add(elementValue);
                //            }
                //        }
                //        value = list;
                //    }
                //}
                //}
                else if (type.IsGenericType)
                {
                    //Type listType = type.GetGenericArguments().Single();
                    Type[] listTypes = type.GetGenericArguments();
                    if (listTypes.Count() == 1)
                    {
                        object listObject = Activator.CreateInstance(type);
                        if (listObject is System.Collections.IList list)
                        {
                            if (token is JArray)
                            {
                                JArray dataArray = token.GetArray();
                                foreach (JToken element in dataArray)
                                {
                                    object elementValue = GetTokenValue(listTypes[0], null, element, rootToken, serializer);
                                    list.Add(elementValue);
                                }
                            }
                            value = list;
                        }
                    }
                }
            }
            return value;
        }

        public static T GetTokenValue<T>(PropertyInfo field, JToken token, JToken rootToken, JsonSerializer serializer = null)
        {
            return (T)JsonExtension.GetTokenValue(typeof(T), field, token, rootToken, serializer);
        }

        public static object GetValueFromReader(JsonReader reader, out bool success)
        {
            success = true;
            switch (reader.TokenType)
            {
                case JsonToken.Null:
                    return null;
                case JsonToken.Boolean:
                    return JToken.Load(reader).Value<bool>();
                case JsonToken.String:
                    return JToken.Load(reader).Value<string>();
                case JsonToken.Integer:
                    return JToken.Load(reader).Value<int>();
                case JsonToken.Float:
                    return JToken.Load(reader).Value<float>();
                case JsonToken.Date:
                    return JToken.Load(reader).Value<DateTime>();
                case JsonToken.Bytes:
                    return JToken.Load(reader).Value<byte[]>();
            }

            success = false;
            return null;
        }
    }
}
