using System;
using System.Security.Cryptography;
using System.Text;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

namespace Kanty.PlayerPrefs
{
    public static class KeyGenerator
    {
        private const string DeviceIdKey = "kanty_device_id";

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern string KantyWebRead(string key);

        [DllImport("__Internal")]
        private static extern void KantyWebWrite(string key, string base64Data);
#endif

        public static byte[] Generate(string salt)
        {
            string source = GetDeviceIdentifier() + salt;

            using SHA256 sha = SHA256.Create();

            return sha.ComputeHash(Encoding.UTF8.GetBytes(source));
        }

        private static string GetDeviceIdentifier()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return GetOrCreateWebDeviceId();
#else
            string id = SystemInfo.deviceUniqueIdentifier;

            if (string.IsNullOrEmpty(id) || id == SystemInfo.unsupportedIdentifier)
                return GetOrCreateFallbackId();

            return id;
#endif
        }

        private static string GetOrCreateFallbackId()
        {
            string id = UnityEngine.PlayerPrefs.GetString(DeviceIdKey, string.Empty);

            if (string.IsNullOrEmpty(id))
            {
                id = Guid.NewGuid().ToString("N");

                UnityEngine.PlayerPrefs.SetString(DeviceIdKey, id);
                UnityEngine.PlayerPrefs.Save();
            }

            return id;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        private static string GetOrCreateWebDeviceId()
        {
            string id = KantyWebRead(DeviceIdKey);

            if (string.IsNullOrEmpty(id))
            {
                id = Guid.NewGuid().ToString("N");

                KantyWebWrite(DeviceIdKey, id);
            }

            return id;
        }
#endif
    }
}
