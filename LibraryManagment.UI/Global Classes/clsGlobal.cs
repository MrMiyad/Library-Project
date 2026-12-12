using LibraryManagment.DTO;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.UI.Global
{
    public  class clsGlobal
    {
        private static string key = "1234567891234567";

        private static string AppName = "LibraryManagmentSystem";
        public static decimal FeePerDay = 100;

        public static UserDTO CurrentUser = null;
        public static void WriteInRegister(string valueName, string valueData)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\Library Managment";
            try
            {
                Registry.SetValue(keyPath, valueName, valueData, RegistryValueKind.String);
            }
            catch (Exception)
            {

            }
        }

        public static void DeleteInRegister(string valueName)
        {
            string keyPath = @"SOFTWARE\Library Managment";

            try
            {

                using (RegistryKey basekey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                {
                    using (RegistryKey key = basekey.OpenSubKey(keyPath, true))
                    {
                        if (key != null)
                        {
                            key.DeleteValue(valueName);

                        }
                    }
                }

            }
            catch (Exception)
            {
            }
        }

        
        public static string Encrypt(string plainText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);

                aesAlg.IV = new byte[aesAlg.BlockSize / 8];

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);


                using (var msEncrypt = new System.IO.MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (var swEncrypt = new System.IO.StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        public static string Decrypt(string cipherText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = new byte[aesAlg.BlockSize / 8];


                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);


                using (var msDecrypt = new System.IO.MemoryStream(Convert.FromBase64String(cipherText)))
                using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (var srDecrypt = new System.IO.StreamReader(csDecrypt))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }

        
        public static void Log(string Message,EventLogEntryType logType)
        {
            //if (!EventLog.SourceExists(AppName))
            //{
            //    EventLog.CreateEventSource(AppName, "Application");
            //}
            //EventLog.WriteEntry(AppName, Message, logType);
        }


    }

}

