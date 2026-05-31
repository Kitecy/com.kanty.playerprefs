using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace Kanty.PlayerPrefs
{
    internal class BaseFileStorage : IFileStorage
    {
        public bool Exists(string fileName)
        {
            return File.Exists(Path.Combine(Application.persistentDataPath, fileName));
        }

        public void Write(string fileName, byte[] data)
        {
            File.WriteAllBytes(Path.Combine(Application.persistentDataPath, fileName), data);
        }

        public byte[] Read(string fileName)
        {
            if (Exists(fileName))
                return File.ReadAllBytes(Path.Combine(Application.persistentDataPath, fileName));
            
            return null;
        }

        public async Task WriteAsync(string fileName, byte[] data)
        {
            try
            {
                await File.WriteAllBytesAsync(Path.Combine(Application.persistentDataPath, fileName), data);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        public async Task<byte[]> ReadAsync(string fileName)
        {
            if (Exists(fileName) == false)
                return null;
            
            try
            {
                return await File.ReadAllBytesAsync(Path.Combine(Application.persistentDataPath, fileName));
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return null;
            }
        }

        public void Delete(string fileName)
        {
            if (Exists(fileName))
            {
                Write(fileName, Array.Empty<byte>());
            }
        }
    }
}