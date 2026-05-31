using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Kanty.PlayerPrefs
{
    internal class Storage
    {
        private Dictionary<string, object> _data = new();
        
        private readonly IEncryptor _encryptor;
        private readonly ISerializer _serializer;
        private readonly IFileStorage _fileStorage;

        private bool _isDirty;
        private bool _isLoaded;
        
        public Storage()
        {
            byte[] key = KeyGenerator.Generate(GetSalt());

            _encryptor = new XOREncryptor(key);
            _serializer = new NewtonsoftSerializer();

#if UNITY_WEBGL && !UNITY_EDITOR
            _fileStorage = new WebFileStorage();
#else
            _fileStorage = new BaseFileStorage();
#endif
        }

        internal Storage(IEncryptor encryptor, ISerializer serializer, IFileStorage fileStorage)
        {
            _encryptor = encryptor;
            _serializer = serializer;
            _fileStorage = fileStorage;
        }

        private static string GetSalt()
        {
            StorageSettings settings = StorageSettings.Load();

            if (settings == null)
            {
                Debug.LogWarning(
                    "Kanty PlayerPrefs: StorageSettings not found in Resources. " +
                    "Open 'Kanty/PlayerPrefs/Settings' and generate a salt.");

                return string.Empty;
            }

            return settings.Salt;
        }

        public bool IsDirty => _isDirty;
        public bool IsLoaded => _isLoaded;

        public bool HasKey(string key)
        {
            Load();
            
            return _data.ContainsKey(key);
        }

        public void SetInt(string key, int value)
        {
            Load();
            
            _data[key] = value;
            _isDirty = true;
        }

        public void SetIntRange(IReadOnlyDictionary<string, int> saves)
        {
            Load();
            
            foreach (KeyValuePair<string, int> save in saves)
            {
                SetInt(save.Key, save.Value);
            }
        }

        public void SetFloat(string key, float value)
        {
            Load();
            
            _data[key] = value;
            _isDirty = true;
        }

        public void SetFloatRange(IReadOnlyDictionary<string, float> saves)
        {
            Load();
            
            foreach (KeyValuePair<string, float> save in saves)
            {
                SetFloat(save.Key, save.Value);
            }
        }

        public void SetString(string key, string value)
        {
            Load();
            
            _data[key] = value;
            _isDirty = true;
        }

        public void SetStringRange(IReadOnlyDictionary<string, string> saves)
        {
            Load();
            
            foreach (KeyValuePair<string, string> save in saves)
            {
                SetString(save.Key, save.Value);
            }
        }

        public void SetBool(string key, bool value)
        {
            Load();
            
            _data[key] = value;
            _isDirty = true;
        }

        public void SetBoolRange(IReadOnlyDictionary<string, bool> saves)
        {
            Load();
            
            foreach (KeyValuePair<string, bool> save in saves)
            {
                SetBool(save.Key, save.Value);
            }
        }
        
        public void SetVector2(string key, Vector2 value)
        {
            Load();
            
            _data[key] = value;
            _isDirty = true;
        }

        public void SetVector2Range(IReadOnlyDictionary<string, Vector2> saves)
        {
            Load();
            
            foreach (KeyValuePair<string, Vector2> save in saves)
            {
                SetVector2(save.Key, save.Value);
            }
        }

        public void SetVector3(string key, Vector3 value)
        {
            Load();
            
            _data[key] = value;
            _isDirty = true;
        }

        public void SetVector3Range(IReadOnlyDictionary<string, Vector3> saves)
        {
            Load();
            
            foreach (KeyValuePair<string, Vector3> save in saves)
            {
                SetVector3(save.Key, save.Value);
            }
        }

        public void Set<T>(string key, T value)
        {
            Load();
            
            _data[key] = value;
            _isDirty = true;
        }

        public void SetRange<T>(IReadOnlyDictionary<string, T> saves)
        {
            Load();
            
            foreach (KeyValuePair<string, T> save in saves)
            {
                Set(save.Key, save.Value);
            }

            _isDirty = true;
        }

        public int GetInt(string key)
        {
            Load();
            
            if (HasKey(key) == false)
                return 0;

            try
            {
                return Convert.ToInt32(_data[key]);
            }
            catch
            {
                return 0;
            }
        }

        public Dictionary<string, int> GetIntRange(string[] keys)
        {
            Load();
            
            Dictionary<string, int> range = new();

            foreach (var key in keys)
            {
                range.Add(key, GetInt(key));
            }

            return range;
        }

        public float GetFloat(string key)
        {
            Load();
            
            if (HasKey(key) == false)
                return 0f;

            try
            {
                return Convert.ToSingle(_data[key]);
            }
            catch
            {
                return 0f;
            }
        }

        public Dictionary<string, float> GetFloatRange(string[] keys)
        {
            Load();
            
            Dictionary<string, float> range = new();

            foreach (var key in keys)
            {
                range.Add(key, GetFloat(key));
            }

            return range;
        }

        public string GetString(string key)
        {
            Load();
            
            if (HasKey(key))
                return _data[key] is string value ?  value : string.Empty;

            return string.Empty;
        }
        
        public Dictionary<string, string> GetStringRange(string[] keys)
        {
            Load();
            
            Dictionary<string, string> range = new();

            foreach (var key in keys)
            {
                range.Add(key, GetString(key));
            }

            return range;
        }

        public bool GetBool(string key)
        {
            Load();
            
            if (HasKey(key))
                return _data[key] is bool value ? value : false;

            return false;
        }

        public Dictionary<string, bool> GetBoolRange(string[] keys)
        {
            Load();
            
            Dictionary<string, bool> range = new();

            foreach (var key in keys)
            {
                range.Add(key, GetBool(key));
            }

            return range;
        }

        public Vector2 GetVector2(string key)
        {
            Load();
            
            if (HasKey(key) == false)
                return Vector2.zero;

            object value = _data[key];

            if (value is Vector2 vector)
                return vector;

            if (value is JObject jObject)
            {
                try
                {
                    return new Vector2(jObject["x"].Value<float>(), jObject["y"].Value<float>());
                }
                catch
                {
                    return Vector2.zero;
                }
            }

            return Vector2.zero;
        }

        public Dictionary<string, Vector2> GetVector2Range(string[] keys)
        {
            Load();
            
            Dictionary<string, Vector2> range = new();

            foreach (var key in keys)
            {
                range.Add(key, GetVector2(key));
            }

            return range;
        }

        public Vector3 GetVector3(string key)
        {
            Load();
            
            if (HasKey(key) == false)
                return Vector3.zero;

            object value = _data[key];

            if (value is Vector3 vector)
                return vector;

            if (value is JObject jObject)
            {
                try
                {
                    return new Vector3(jObject["x"].Value<float>(), jObject["y"].Value<float>(), jObject["z"].Value<float>());
                }
                catch
                {
                    return Vector3.zero;
                }
            }

            return Vector3.zero;
        }

        public Dictionary<string, Vector3> GetVector3Range(string[] keys)
        {
            Load();
            
            Dictionary<string, Vector3> range = new();

            foreach (var key in keys)
            {
                range.Add(key, GetVector3(key));
            }

            return range;
        }

        public T Get<T>(string key)
        {
            Load();
            
            if (HasKey(key) == false)
                return default;

            object value = _data[key];

            if (value is T typed)
                return typed;

            if (value is JObject jObject)
            {
                try
                {
                    return jObject.ToObject<T>();
                }
                catch
                {
                    return default;
                }
            }

            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return default;
            }
        }
        
        public Dictionary<string, T> GetRange<T>(string[] keys)
        {
            Load();
            
            Dictionary<string, T> range = new();

            foreach (var key in keys)
            {
                range.Add(key, Get<T>(key));
            }

            return range;
        }

        public Type GetValueType(string key)
        {
            Load();

            if (HasKey(key) == false)
                return null;
            
            return _data[key]?.GetType();
        }

        public Dictionary<string, object> GetAll()
        {
            Load();
            return new Dictionary<string, object>(_data);
        }

        public void Delete(string key)
        {
            Load();
            
            _data.Remove(key);
            
            _isDirty = true;
        }

        public void DeleteRange(params string[] keys)
        {
            Load();
            
            foreach (string key in keys)
            {
                Delete(key);
            }
        }
        
        public void DeleteAll()
        {
            Load();
            
            _data.Clear();
            
            _isDirty = true;
        }

        public void Save()
        {
            if (_isDirty == false)
                return;
            
            string saveData = _serializer.Serialize(_data);
            byte[] encryptedData = _encryptor.Encrypt(Encoding.UTF8.GetBytes(saveData));
            
            _fileStorage.Write("save.dat", encryptedData);
            
            _isDirty = false;
        }

        public async Task SaveAsync()
        {
            if (_isDirty == false)
                return;
            
            string saveData = _serializer.Serialize(_data);
            byte[] encryptedData = _encryptor.Encrypt(Encoding.UTF8.GetBytes(saveData));
            
            await _fileStorage.WriteAsync("save.dat", encryptedData);
            
            _isDirty = false;
        }

        public void Load()
        {
            if (_isLoaded)
                return;
            
            byte[] encryptedData = _fileStorage.Read("save.dat");

            if (encryptedData == null)
            {
                _data = new();
                _isLoaded = true;
                return;
            }
            
            byte[] decryptedData = _encryptor.Decrypt(encryptedData);
            
            string data = Encoding.UTF8.GetString(decryptedData);

            _data = _serializer.Deserialize(data);

            _isLoaded = true;
        }

        public async Task LoadAsync()
        {
            if (_isLoaded)
                return;
            
            byte[] encryptedData = await _fileStorage.ReadAsync("save.dat");
            
            if (encryptedData == null)
            {
                _data = new();
                _isLoaded = true;
                return;
            }
            
            byte[] decryptedData = _encryptor.Decrypt(encryptedData);
            
            string data = Encoding.UTF8.GetString(decryptedData);
            
            _data = _serializer.Deserialize(data);
            
            _isLoaded = true;
        }
    }
}
