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

        private static string AppName = "LibraryManagmentSystem";
        public static decimal FeePerDay = 100;

        public static UserDTO CurrentUser = null;
        public static void WriteInRegister(string valueName, string valueData)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\Library Management";
            try
            {
                Registry.SetValue(keyPath, valueName, valueData, RegistryValueKind.String);
            }
            catch (Exception)
            {

            }
        }

        public static string ReadInRegister(string valueName)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\Library Management";
            try
            {
                return Registry.GetValue(keyPath, valueName, null)?.ToString();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static void DeleteInRegister(string valueName)
        {
            string keyPath = @"SOFTWARE\Library Management";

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


        public static string ComputeHash(string Input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashbyte = sha256.ComputeHash(Encoding.UTF8.GetBytes(Input));
                return BitConverter.ToString(hashbyte).Replace("-", "").ToLower();

            }
        }

        
<<<<<<< HEAD
        public static void Log(string Message,EventLogEntryType logType)
        {
            //if (!EventLog.SourceExists(AppName))
            //{
            //    EventLog.CreateEventSource(AppName, "Application");
            //}
            //EventLog.WriteEntry(AppName, Message, logType);
        }
=======
>>>>>>> 6dd0059 (feat: add log event and update user password security)


    }

}

