using System.Collections.Generic;
using UnityEngine;

namespace Kanty.PlayerPrefs
{
    public static class Extensions
    {
        #region Int extensions
        public static void Save(this int value, string key)
        {
            KPlayerPrefs.SetInt(key, value);
        }

        /// <summary>
        /// Saves data as key[N] = values[N].
        /// </summary>
        /// <param name="values"></param>
        /// <param name="keys"></param>
        public static void Save(this int[] values, string[] keys)
        {
            Dictionary<string, int> saves = new();

            for (int i = 0; i < keys.Length; i++)
            {
                saves.Add(keys[i], values[i]);
            }
            
            KPlayerPrefs.SetIntRange(saves);
        }
        #endregion

        #region Float extensions
        public static void Save(this float value, string key)
        {
            KPlayerPrefs.SetFloat(key, value);
        }

        /// <summary>
        /// Saves data as key[N] = values[N].
        /// </summary>
        /// <param name="values"></param>
        /// <param name="keys"></param>
        public static void Save(this float[] values, string[] keys)
        {
            Dictionary<string, float> saves = new();

            for (int i = 0; i < keys.Length; i++)
            {
                saves.Add(keys[i], values[i]);
            }
            
            KPlayerPrefs.SetFloatRange(saves);
        }
        #endregion

        #region String extensions
        public static void Save(this string value, string key)
        {
            KPlayerPrefs.SetString(key, value);
        }

        /// <summary>
        /// Saves data as key[N] = values[N].
        /// </summary>
        /// <param name="values"></param>
        /// <param name="keys"></param>
        public static void Save(this string[] values, string[] keys)
        {
            Dictionary<string, string> saves = new();

            for (int i = 0; i < keys.Length; i++)
            {
                saves.Add(keys[i], values[i]);
            }
            
            KPlayerPrefs.SetStringRange(saves);
        }
        #endregion

        #region Bool extensions        
        public static void Save(this bool value, string key)
        {
            KPlayerPrefs.SetBool(key, value);
        }

        /// <summary>
        /// Saves data as key[N] = values[N].
        /// </summary>
        /// <param name="values"></param>
        /// <param name="keys"></param>
        public static void Save(this bool[] values, string[] keys)
        {
            Dictionary<string, bool> saves = new();

            for (int i = 0; i < keys.Length; i++)
            {
                saves.Add(keys[i], values[i]);
            }
            
            KPlayerPrefs.SetBoolRange(saves);
        }
        #endregion

        #region Vector2 extensions
        public static void Save(this Vector2 value, string key)
        {
            KPlayerPrefs.SetVector2(key, value);
        }

        /// <summary>
        /// Saves data as key[N] = values[N].
        /// </summary>
        /// <param name="values"></param>
        /// <param name="keys"></param>
        public static void Save(this Vector2[] values, string[] keys)
        {
            Dictionary<string, Vector2> saves = new();

            for (int i = 0; i < keys.Length; i++)
            {
                saves.Add(keys[i], values[i]);
            }
            
            KPlayerPrefs.SetVector2Range(saves);
        }
        #endregion

        #region Vector3 extensions
        public static void Save(this Vector3 value, string key)
        {
            KPlayerPrefs.SetVector3(key, value);
        }

        /// <summary>
        /// Saves data as key[N] = values[N].
        /// </summary>
        /// <param name="values"></param>
        /// <param name="keys"></param>
        public static void Save(this Vector3[] values, string[] keys)
        {
            Dictionary<string, Vector3> saves = new();

            for (int i = 0; i < keys.Length; i++)
            {
                saves.Add(keys[i], values[i]);
            }
            
            KPlayerPrefs.SetVector3Range(saves);
        }
        #endregion

        #region Custom types extensions
        public static void Save<T>(this T value, string key)
        {
            KPlayerPrefs.Set(key, value);
        }

        public static void Save<T>(this T[] values, string[] keys)
        {
            Dictionary<string, T> saves = new();

            for (int i = 0; i < keys.Length; i++)
            {
                saves.Add(keys[i], values[i]);
            }
            
            KPlayerPrefs.SetRange(saves);
        }
        #endregion
    }
}

