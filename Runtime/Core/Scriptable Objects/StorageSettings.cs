using UnityEngine;

namespace Kanty.PlayerPrefs
{
    public class StorageSettings : ScriptableObject
    {
        public const string ResourceName = "KantyStorageSettings";

        [SerializeField] private string _salt = string.Empty;

        public string Salt => _salt;

        public static StorageSettings Load()
        {
            return Resources.Load<StorageSettings>(ResourceName);
        }
    }
}
