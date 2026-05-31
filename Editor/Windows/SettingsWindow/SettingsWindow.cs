using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kanty.PlayerPrefs.Editor
{
    public class SettingsWindow : EditorWindow
    {
        private const int SaltByteLength = 24;

        private StorageSettings _settings;
        private TextField _saltField;

        [MenuItem("Kanty/PlayerPrefs/Settings")]
        public static void Open()
        {
            SettingsWindow window = GetWindow<SettingsWindow>();
            window.titleContent = new GUIContent("Kanty Settings");
            window.Show();
        }

        private void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingTop = 8;
            root.style.paddingBottom = 8;
            root.style.paddingLeft = 8;
            root.style.paddingRight = 8;

            Label title = new("Storage Settings");
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginBottom = 6;
            root.Add(title);

            _settings = GetOrCreateSettings();

            if (_settings == null)
            {
                root.Add(new HelpBox(
                    "Could not locate the package Resources folder to create StorageSettings.",
                    HelpBoxMessageType.Error));

                return;
            }

            _saltField = new TextField("Salt")
            {
                value = _settings.Salt,
                isReadOnly = true,
                multiline = true,
            };
            _saltField.style.whiteSpace = WhiteSpace.Normal;
            root.Add(_saltField);

            Button generateButton = new(OnGenerateClicked) { text = "Generate New Salt" };
            generateButton.style.marginTop = 6;
            generateButton.style.height = 24;
            root.Add(generateButton);

            root.Add(new HelpBox(
                "The salt is part of the encryption key. Regenerating it makes all EXISTING saves unreadable.",
                HelpBoxMessageType.Warning));
        }

        private void OnGenerateClicked()
        {
            bool confirmed = EditorUtility.DisplayDialog(
                "Generate New Salt",
                "Regenerating the salt changes the encryption key. " +
                "All existing saves will become unreadable.\n\nContinue?",
                "Generate",
                "Cancel");

            if (confirmed == false)
                return;

            string salt = GenerateSalt();

            SerializedObject serialized = new(_settings);
            serialized.FindProperty("_salt").stringValue = salt;
            serialized.ApplyModifiedProperties();

            AssetDatabase.SaveAssets();

            _saltField.value = salt;
        }

        private static StorageSettings GetOrCreateSettings()
        {
            StorageSettings settings = StorageSettings.Load();

            if (settings != null)
                return settings;

            string assetPath = ResolveAssetPath();

            if (string.IsNullOrEmpty(assetPath))
                return null;

            string directory = Path.GetDirectoryName(assetPath);

            if (AssetDatabase.IsValidFolder(directory) == false)
            {
                Directory.CreateDirectory(Path.GetFullPath(directory));
                AssetDatabase.Refresh();
            }

            settings = CreateInstance<StorageSettings>();

            AssetDatabase.CreateAsset(settings, assetPath);
            AssetDatabase.SaveAssets();

            return settings;
        }

        private static string ResolveAssetPath()
        {
            string[] guids = AssetDatabase.FindAssets("StorageSettings t:MonoScript");

            foreach (string guid in guids)
            {
                string scriptPath = AssetDatabase.GUIDToAssetPath(guid);

                if (scriptPath.EndsWith("/StorageSettings.cs") == false)
                    continue;

                string[] parts = scriptPath.Split('/');

                if (parts.Length < 2)
                    continue;

                string packageRoot = parts[0] + "/" + parts[1];

                return packageRoot + "/Runtime/Resources/" + StorageSettings.ResourceName + ".asset";
            }

            return null;
        }

        private static string GenerateSalt()
        {
            byte[] bytes = new byte[SaltByteLength];

            RandomNumberGenerator.Fill(bytes);

            return Convert.ToBase64String(bytes);
        }
    }
}
