using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Kanty.PlayerPrefs
{
    public static class KPlayerPrefs
    {
        private static readonly Storage s_storage = new();

        [RuntimeInitializeOnLoadMethod]
        private static void Initialize()
        {
            GameObject playerPrefs = new GameObject();
            playerPrefs.AddComponent<KPlayerPrefsComponent>();
            playerPrefs.hideFlags = HideFlags.HideAndDontSave;                        
        }
        
        public static bool HasKey(string key)
        {
            return s_storage.HasKey(key);
        }
        
        #region Setters
        public static void SetInt(string key, int value)
        {
            s_storage.SetInt(key, value);
        }
        
        public static void SetIntRange(IReadOnlyDictionary<string, int> saves)
        {
            s_storage.SetIntRange(saves);
        }

        public static void SetFloat(string key, float value)
        {
            s_storage.SetFloat(key, value);
        }

        public static void SetFloatRange(IReadOnlyDictionary<string, float> saves)
        {
            s_storage.SetFloatRange(saves);
        }

        public static void SetString(string key, string value)
        {
            s_storage.SetString(key, value);
        }

        public static void SetStringRange(IReadOnlyDictionary<string, string> saves) 
        {
            s_storage.SetStringRange(saves);
        }

        public static void SetBool(string key, bool value)
        {
            s_storage.SetBool(key, value);
        }

        public static void SetBoolRange(IReadOnlyDictionary<string, bool> saves)
        {
            s_storage.SetBoolRange(saves);
        }

        public static void SetVector3(string key, Vector3 value)
        {
            s_storage.SetVector3(key, value);
        }

        public static void SetVector3Range(IReadOnlyDictionary<string, Vector3> saves)
        {
            s_storage.SetVector3Range(saves);
        }

        public static void SetVector2(string key, Vector2 value)
        {
            s_storage.SetVector2(key, value);
        }

        public static void SetVector2Range(IReadOnlyDictionary<string, Vector2> saves)
        {
            s_storage.SetVector2Range(saves);
        }

        public static void Set<T>(string key, T value)
        {
            s_storage.Set(key, value);
        }

        public static void SetRange<T>(IReadOnlyDictionary<string, T> saves)
        {
            s_storage.SetRange(saves);
        }
        #endregion

        #region Getters
        public static int GetInt(string key)
        {
            return s_storage.GetInt(key);
        }

        public static IReadOnlyDictionary<string, int> GetIntRange(string[] keys)
        {
            return s_storage.GetIntRange(keys);
        }

        public static float GetFloat(string key)
        {
            return s_storage.GetFloat(key);
        }
        
        public static IReadOnlyDictionary<string, float> GetFloatRange(string[] keys)
        {
            return s_storage.GetFloatRange(keys);
        }

        public static string GetString(string key)
        {
            return s_storage.GetString(key);
        }

        public static IReadOnlyDictionary<string, string> GetStringRange(string[] keys)
        {
            return s_storage.GetStringRange(keys);
        }

        public static bool GetBool(string key)
        {
            return s_storage.GetBool(key);
        }

        public static IReadOnlyDictionary<string, bool> GetBoolRange(string[] keys)
        {
            return s_storage.GetBoolRange(keys);
        }

        public static Vector2 GetVector2(string key)
        {
            return s_storage.GetVector2(key);
        }

        public static IReadOnlyDictionary<string, Vector2> GetVector2Range(string[] keys)
        {
            return s_storage.GetVector2Range(keys);
        }

        public static Vector3 GetVector3(string key)
        {
            return s_storage.GetVector3(key);
        }

        public static IReadOnlyDictionary<string, Vector3> GetVector3Range(string[] keys)
        {
            return s_storage.GetVector3Range(keys);
        }

        public static T Get<T>(string key)
        {
            return s_storage.Get<T>(key);
        }

        public static Dictionary<string, T> GetRange<T>(string[] keys)
        {
            return s_storage.GetRange<T>(keys);
        }

        public static Type GetValueType(string key)
        {
            return s_storage.GetValueType(key);
        }
        
        public static Dictionary<string, object> GetAll()
        {
            return s_storage.GetAll();
        }
        #endregion

        public static void Delete(string key)
        {
            s_storage.Delete(key);
        }

        public static void DeleteRange(params string[] keys)
        {
            s_storage.DeleteRange(keys);
        }
        
        public static void DeleteAll()
        {
            s_storage.DeleteAll();
        }

        public static void Save()
        {
            s_storage.Save();
        }

        public static async void SaveAsync()
        {
            await s_storage.SaveAsync();
        }

        public static void Load()
        {
            s_storage.Load();
        }

        public static async void LoadAsync()
        {
            await s_storage.LoadAsync();
        }

        [MenuItem("Kanty/PlayerPrefs/DeleteAll")]
        private static void DeleteAllForEditor()
        {
            DeleteAll();
            Save();
        }
    }
}