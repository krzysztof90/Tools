using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Tools
{
    public class LoginProfile
    {
        public string Login { get; set; }
        //protected string EncryptedPassword { get; set; }
        public string EncryptedPassword { get; set; }
        public List<string> EncryptedAdditionalAuthorization { get; set; }
        [XmlIgnore]
        public List<string> EncryptedPasswords
        {
            get
            {
                List<string> result = new List<string>();
                result.Add(EncryptedPassword);
                if (AdditionalAuthorizationData != null)
                    //result.AddRange(EncryptedAdditionalAuthorization);
                    for (int i = 0; i < AdditionalAuthorizationData.Count; i++)
                        result.Add(EncryptedAdditionalAuthorization != null && EncryptedAdditionalAuthorization.Count > i ? EncryptedAdditionalAuthorization[i] : null);
                return result;
            }
        }
        [XmlIgnore]
        public virtual List<(Type type, string name)> AdditionalAuthorizationData => null;

        public LoginProfile()
        {
        }

        public LoginProfile(string login, string encryptedPassword, List<string> encryptedAdditionalAuthorization)
        {
            Login = login;
            EncryptedPassword = encryptedPassword;
            EncryptedAdditionalAuthorization = encryptedAdditionalAuthorization;
        }

        public LoginProfile(string login) : this(login, null, null)
        {
        }

        public virtual bool CheckProfileNotEmpty()
        {
            return EncryptedPassword != null;
        }

        public string GetPassword(Func<string, string> promptPassword)
        {
            return StringEncryptor.GetPassword(EncryptedPassword,
                (bool encryptPassword) => promptPassword(encryptPassword ? "Hasło szyfrujące" : "Hasło"),
                "Zły ciąg wejściowy", "Złe hasło");
        }

        public List<string> GetPasswords(Func<string, int, object> promptPassword, string title = null)
        {
            string dataTitle = title != null ? $" ({title})" : String.Empty;

            return StringEncryptor.GetPasswords(EncryptedPasswords,
                (bool encryptPassword, int i) => promptPassword(encryptPassword ? ("Hasło szyfrujące" + dataTitle) : (i == 0 ? ("Hasło" + dataTitle) : AdditionalAuthorizationData[i - 1].name), i - 1),
                "Zły ciąg wejściowy", "Złe hasło");
        }

        public override bool Equals(object obj) => this.Equals(obj as LoginProfile);

        public virtual bool Equals(LoginProfile p)
        {
            if (p is null)
                return false;

            if (Object.ReferenceEquals(this, p))
                return true;

            if (this.GetType() != p.GetType())
                return false;

            return Login == p.Login;
        }
    }
}
