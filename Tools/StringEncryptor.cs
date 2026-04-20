//from https://stackoverflow.com/questions/10168240/encrypting-decrypting-a-string-in-c-sharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Tools
{
    public static class StringEncryptor
    {
        private const int Keysize = 256;
        private const int DerivationIterations = 1000;

        public static string Encrypt(string plainText, string passPhrase)
        {
            byte[] saltStringBytes = Generate256BitsOfRandomEntropy();
            byte[] ivStringBytes = Generate256BitsOfRandomEntropy();
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            using (Rfc2898DeriveBytes password = new Rfc2898DeriveBytes(passPhrase, saltStringBytes, DerivationIterations))
            {
                byte[] keyBytes = password.GetBytes(Keysize / 8);
                using (RijndaelManaged symmetricKey = new RijndaelManaged())
                {
                    symmetricKey.BlockSize = 256;
                    symmetricKey.Mode = CipherMode.CBC;
                    symmetricKey.Padding = PaddingMode.PKCS7;
                    using (ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, ivStringBytes))
                    {
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                            {
                                cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                                cryptoStream.FlushFinalBlock();
                                byte[] cipherTextBytes = saltStringBytes;
                                cipherTextBytes = cipherTextBytes.Concat(ivStringBytes).ToArray();
                                cipherTextBytes = cipherTextBytes.Concat(memoryStream.ToArray()).ToArray();
                                return Convert.ToBase64String(cipherTextBytes);
                            }
                        }
                    }
                }
            }
        }

        public static string Decrypt(string cipherText, string passPhrase, string wrongPassPhraseErrorMessage = null, string wrongPasswordErrorMessage = null)
        {
            byte[] cipherTextBytesWithSaltAndIv;
            try
            {
                cipherTextBytesWithSaltAndIv = Convert.FromBase64String(cipherText);
            }
            catch (FormatException exception)
            {
                throw new DecryptInputException(wrongPassPhraseErrorMessage, exception);
            }
            byte[] saltStringBytes = cipherTextBytesWithSaltAndIv.Take(Keysize / 8).ToArray();
            byte[] ivStringBytes = cipherTextBytesWithSaltAndIv.Skip(Keysize / 8).Take(Keysize / 8).ToArray();
            byte[] cipherTextBytes = cipherTextBytesWithSaltAndIv.Skip((Keysize / 8) * 2).Take(cipherTextBytesWithSaltAndIv.Length - ((Keysize / 8) * 2)).ToArray();

            try
            {
                using (Rfc2898DeriveBytes password = new Rfc2898DeriveBytes(passPhrase, saltStringBytes, DerivationIterations))
                {
                    byte[] keyBytes = password.GetBytes(Keysize / 8);
                    using (RijndaelManaged symmetricKey = new RijndaelManaged())
                    {
                        symmetricKey.BlockSize = 256;
                        symmetricKey.Mode = CipherMode.CBC;
                        symmetricKey.Padding = PaddingMode.PKCS7;
                        try
                        {
                            using (ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, ivStringBytes))
                            {
                                using (MemoryStream memoryStream = new MemoryStream(cipherTextBytes))
                                {
                                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                                    {
                                        byte[] plainTextBytes = new byte[cipherTextBytes.Length];
                                        int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                                        return Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
                                    }
                                }
                            }
                        }
                        catch (CryptographicException exception)
                        {
                            throw new PasswordException(wrongPasswordErrorMessage, exception);
                        }
                    }
                }
            }
            catch (ArgumentException exception)
            {
                throw new DecryptInputException(wrongPassPhraseErrorMessage, exception);
            }
        }

        public static string GetPassword(string encryptedPassword, Func<bool, string> insertPassword, string wrongPassPhraseErrorMessage = null, string wrongPasswordErrorMessage = null)
        {
            string decryptedPassword = null;
            if (!String.IsNullOrEmpty(encryptedPassword))
            {
                string passPhrase = insertPassword(true);
                if (passPhrase != null)
                    decryptedPassword = StringEncryptor.Decrypt(encryptedPassword, passPhrase, wrongPassPhraseErrorMessage, wrongPasswordErrorMessage);
            }
            return decryptedPassword ?? insertPassword(false);
        }

        public static List<string> GetPasswords(List<string> encryptedPasswords, Func<bool, int, object> insertPassword, string wrongPassPhraseErrorMessage = null, string wrongPasswordErrorMessage = null)
        {
            List<string> result = new List<string>();
            string passPhrase = null;
            bool passPhraseSet = false;
            for (int i = 0; i < encryptedPasswords.Count; i++)
            {
                if (!String.IsNullOrEmpty(encryptedPasswords[i]))
                {
                    if (!passPhraseSet)
                    {
                        passPhrase = insertPassword(true, 0) as string;
                        passPhraseSet = true;
                    }
                    if (passPhrase != null)
                    {
                        string decryptedPassword = StringEncryptor.Decrypt(encryptedPasswords[i], passPhrase, wrongPassPhraseErrorMessage, wrongPasswordErrorMessage);
                        result.Add(decryptedPassword);
                    }
                }

                if (String.IsNullOrEmpty(encryptedPasswords[i]) || passPhrase == null)
                {
                    object password = insertPassword(false, i);
                    if (password == null)
                        return null;
                    result.Add(password.ToString());
                }
            }
            return result;
        }

        private static byte[] Generate256BitsOfRandomEntropy()
        {
            byte[] randomBytes = new byte[32];
            using (RNGCryptoServiceProvider rngCsp = new RNGCryptoServiceProvider())
            {
                rngCsp.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        public static string CreateMD5(string input)
        {
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }

    public class PasswordException : Exception
    {
        public PasswordException(string message, Exception innerException) : base(message, innerException)
        { }
    }
    public class DecryptInputException : Exception
    {
        public DecryptInputException(string message, Exception innerException) : base(message, innerException)
        { }
    }
}
