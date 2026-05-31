using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Kanty.PlayerPrefs
{
    internal class WebFileStorage : IFileStorage
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern int KantyWebExists(string key);

        [DllImport("__Internal")]
        private static extern void KantyWebWrite(string key, string base64Data);

        [DllImport("__Internal")]
        private static extern string KantyWebRead(string key);

        [DllImport("__Internal")]
        private static extern void KantyWebDelete(string key);
#endif

        public bool Exists(string fileName)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return KantyWebExists(fileName) == 1;
#else
            return false;
#endif
        }

        public void Write(string fileName, byte[] data)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            KantyWebWrite(fileName, Convert.ToBase64String(data));
#endif
        }

        public Task WriteAsync(string fileName, byte[] data)
        {
            Write(fileName, data);

            return Task.CompletedTask;
        }

        public byte[] Read(string fileName)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            string base64 = KantyWebRead(fileName);

            if (string.IsNullOrEmpty(base64))
                return null;

            return Convert.FromBase64String(base64);
#else
            return null;
#endif
        }

        public Task<byte[]> ReadAsync(string fileName)
        {
            return Task.FromResult(Read(fileName));
        }

        public void Delete(string fileName)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            KantyWebDelete(fileName);
#endif
        }
    }
}
