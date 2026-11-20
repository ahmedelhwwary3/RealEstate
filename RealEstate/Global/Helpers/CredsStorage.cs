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
        public const string RememberMeKey = "RememberMeKey";
        public static void SaveCredentialsToRegistry((string username, string password) creds)
        {
            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(
                RegistryHive.CurrentUser,
                RegistryView.Registry64))
            using (RegistryKey subKey = baseKey.CreateSubKey(
                PathSubKey, writable: true))
            {
                subKey.SetValue(
                    UserNameKey,
                    creds.username,
                    RegistryValueKind.String);

                subKey.SetValue(
                    PasswordKey,
                    creds.password,
                    RegistryValueKind.String);
            }
        }

        public static void RemoveCredentialsFromRegistry( )
        {
            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(
                RegistryHive.CurrentUser,
                RegistryView.Registry64))
            using (RegistryKey subKey = baseKey.CreateSubKey(
                PathSubKey, writable: true))
            {
                subKey.SetValue(
                    UserNameKey,
                    string.Empty,
                    RegistryValueKind.String);

                subKey.SetValue(
                    PasswordKey,
                    string.Empty,
                    RegistryValueKind.String);
            }
        }

        public static void SaveRememberMeToRegistry(bool rememberMe)
        {
            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(
                RegistryHive.CurrentUser,
                RegistryView.Registry64))
            using (RegistryKey subKey = baseKey.CreateSubKey(
                PathSubKey, writable: true))
            {
                subKey.SetValue(
                    RememberMeKey,
                    rememberMe ? 1 : 0,
                    RegistryValueKind.DWord);
            }
        }

        public static void GetRememberMeFromRegistry(out bool rememberMe)
        {
            rememberMe = false;

            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(
                RegistryHive.CurrentUser,
                RegistryView.Registry64))
            using (RegistryKey subKey = baseKey.OpenSubKey(
                PathSubKey,
                writable: false))
            {
                if (subKey == null)
                    return;

                object value = subKey.GetValue(RememberMeKey);

                if (value is int intValue)
                    rememberMe = intValue != 0;
            }
        }

        public static void GetCredentialsFromRegistry(out (string username, string password) creds)
        {
            creds = (string.Empty, string.Empty);

            if (!Environment.Is64BitProcess)
                return;

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(
                RegistryHive.CurrentUser,
                RegistryView.Registry64))
            using (RegistryKey subKey = baseKey.OpenSubKey(
                PathSubKey,
                writable: false))
            {
                if (subKey == null)
                    return;

                creds.username = subKey.GetValue(UserNameKey) as string
                    ?? string.Empty;

                creds.password = subKey.GetValue(PasswordKey) as string
                    ?? string.Empty;
            }
        }
    }
}
