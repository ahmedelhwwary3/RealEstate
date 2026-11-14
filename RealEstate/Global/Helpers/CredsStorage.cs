using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace RealEstate.Global.Helpers
{
    public static class CredsStorage
    {
        public const string PathSubKey = "RealEstateCredentials";
        public const string UserNameKey = "Username";
        public const string PasswordKey = "Password";
        public static void SaveCredentialsToRegistry((string username, string passwprd) creds)
        {
            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
            using (RegistryKey subKey = baseKey?.CreateSubKey(PathSubKey, writable: true))
            {
                subKey?.SetValue(UserNameKey,
                    creds.username, RegistryValueKind.DWord);

                subKey?.SetValue(PasswordKey,
                    creds.passwprd, RegistryValueKind.DWord);
            }
        }

        public static void GetCredentialsFromRegistry(out (string username, string password) creds)
        {
            creds.username = string.Empty;
            creds.password = string.Empty;
            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
            using (RegistryKey subKey = baseKey?.OpenSubKey(PathSubKey, writable: false))
            {
                if (subKey == null)
                    return;

                creds.username = subKey.GetValue(UserNameKey, string.Empty).ToString();

                creds.password = subKey
                    .GetValue(PasswordKey, string.Empty).ToString();
            }
        }
    }
}
