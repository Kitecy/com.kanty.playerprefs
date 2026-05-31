using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kanty.PlayerPrefs.Editor
{
    public class StorageWindow : EditorWindow
    {
        private static readonly List<string> s_typeOptions = new()
        {
            "Int",
            "Float",
            "String",
            "Bool",
            "Vector2",
            "Vector3",
        };

        private VisualElement _listContainer;
        private TextField _newKeyField;
        private DropdownField _newTypeField;
        private VisualElement _newValueContainer;
        private VisualElement _newValueField;

        [MenuItem("Kanty/PlayerPrefs/Storage")]
        public static void Open()
        {
            StorageWindow window = GetWindow<StorageWindow>();
            window.titleContent = new GUIContent("Kanty Storage");
            window.Show();
        }

        private void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.AddToClassList("kanty-root");

            StyleSheet styleSheet = LoadStyleSheet();

            if (styleSheet != null)
                root.styleSheets.Add(styleSheet);

            Toolbar toolbar = new();

            ToolbarButton refreshButton = new(Rebuild) { text = "Refresh" };
            ToolbarButton saveButton = new(OnSaveClicked) { text = "Save" };
            ToolbarButton deleteAllButton = new(OnDeleteAllClicked) { text = "Delete All" };

            toolbar.Add(refreshButton);
            toolbar.Add(saveButton);
            toolbar.Add(deleteAllButton);

            ScrollView scroll = new();
            scroll.style.flexGrow = 1;

            _listContainer = scroll.contentContainer;

            root.Add(toolbar);
            root.Add(CreateAddBar());
            root.Add(scroll);

            Rebuild();
        }

        private VisualElement CreateAddBar()
        {
            VisualElement bar = new();
            bar.AddToClassList("kanty-add-bar");

            Label title = new("New entry");
            title.AddToClassList("kanty-add-bar__title");
            bar.Add(title);

            _newKeyField = new TextField("Key") { value = string.Empty };
            _newKeyField.style.flexGrow = 1;

            VisualElement valueRow = new();
            valueRow.style.flexDirection = FlexDirection.Row;
            valueRow.style.alignItems = Align.Center;
            valueRow.style.marginTop = 2;

            _newValueContainer = new VisualElement();
            _newValueContainer.style.flexDirection = FlexDirection.Row;
            _newValueContainer.style.flexGrow = 1;

            _newTypeField = new DropdownField(s_typeOptions, 0);
            _newTypeField.style.width = 100;
            _newTypeField.style.marginLeft = 6;
            _newTypeField.RegisterValueChangedCallback(_ => RebuildNewValueField());

            valueRow.Add(_newValueContainer);
            valueRow.Add(_newTypeField);

            Button addButton = new(OnAddClicked) { text = "Add" };
            addButton.AddToClassList("kanty-add-button");

            bar.Add(_newKeyField);
            bar.Add(valueRow);
            bar.Add(addButton);

            RebuildNewValueField();

            return bar;
        }

        private void RebuildNewValueField()
        {
            _newValueContainer.Clear();

            _newValueField = CreateInputField(_newTypeField.value);
            _newValueField.style.flexGrow = 1;

            _newValueContainer.Add(_newValueField);
        }

        private VisualElement CreateInputField(string type)
        {
            switch (type)
            {
                case "Int":
                    return new IntegerField("Value");

                case "Float":
                    return new FloatField("Value");

                case "Bool":
                    return new Toggle("Value");

                case "Vector2":
                    return new Vector2Field("Value");

                case "Vector3":
                    return new Vector3Field("Value");

                default:
                    return new TextField("Value");
            }
        }

        private void Rebuild()
        {
            _listContainer.Clear();

            IReadOnlyDictionary<string, object> data = KPlayerPrefs.GetAll();

            if (data.Count == 0)
            {
                Label empty = new("Storage is empty.");
                empty.AddToClassList("kanty-empty");

                _listContainer.Add(empty);

                return;
            }

            // снимок ключей, чтобы безопасно удалять записи во время работы окна
            List<string> keys = new(data.Keys);

            for (int i = 0; i < keys.Count; i++)
            {
                _listContainer.Add(CreateRow(keys[i], data[keys[i]], i));
            }
        }

        private VisualElement CreateRow(string key, object value, int index)
        {
            VisualElement row = new();
            row.AddToClassList("kanty-row");

            if (index % 2 == 1)
                row.AddToClassList("kanty-row--odd");

            Label keyLabel = new(key);
            keyLabel.AddToClassList("kanty-row__key");

            VisualElement valueField = CreateValueField(key, value);
            valueField.AddToClassList("kanty-row__value");

            Button deleteButton = new(() => OnDeleteClicked(key)) { text = "✕" };
            deleteButton.AddToClassList("kanty-delete-button");

            row.Add(keyLabel);
            row.Add(valueField);
            row.Add(deleteButton);

            return row;
        }

        private VisualElement CreateValueField(string key, object value)
        {
            switch (value)
            {
                case int intValue:
                {
                    IntegerField field = new() { value = intValue };
                    field.RegisterValueChangedCallback(evt => KPlayerPrefs.Set(key, evt.newValue));

                    return field;
                }

                case long longValue:
                {
                    LongField field = new() { value = longValue };
                    field.RegisterValueChangedCallback(evt => KPlayerPrefs.Set(key, evt.newValue));

                    return field;
                }

                case float floatValue:
                {
                    FloatField field = new() { value = floatValue };
                    field.RegisterValueChangedCallback(evt => KPlayerPrefs.Set(key, evt.newValue));

                    return field;
                }

                case double doubleValue:
                {
                    DoubleField field = new() { value = doubleValue };
                    field.RegisterValueChangedCallback(evt => KPlayerPrefs.Set(key, evt.newValue));

                    return field;
                }

                case bool boolValue:
                {
                    Toggle field = new() { value = boolValue };
                    field.RegisterValueChangedCallback(evt => KPlayerPrefs.Set(key, evt.newValue));

                    return field;
                }

                case string stringValue:
                {
                    TextField field = new() { value = stringValue };
                    field.RegisterValueChangedCallback(evt => KPlayerPrefs.Set(key, evt.newValue));

                    return field;
                }

                case Vector2 vector2Value:
                {
                    Vector2Field field = new() { value = vector2Value };
                    field.RegisterValueChangedCallback(evt => KPlayerPrefs.Set(key, evt.newValue));

                    return field;
                }

                case Vector3 vector3Value:
                {
                    Vector3Field field = new() { value = vector3Value };
                    field.RegisterValueChangedCallback(evt => KPlayerPrefs.Set(key, evt.newValue));

                    return field;
                }

                default:
                    return CreateReadOnlyJsonField(value);
            }
        }

        private VisualElement CreateReadOnlyJsonField(object value)
        {
            TextField field = new()
            {
                value = ToJson(value),
                isReadOnly = true,
                multiline = true,
            };

            field.AddToClassList("kanty-json");

            return field;
        }

        private void OnAddClicked()
        {
            string key = _newKeyField.value?.Trim();

            if (string.IsNullOrEmpty(key))
            {
                EditorUtility.DisplayDialog("Add key", "Key cannot be empty.", "OK");

                return;
            }

            if (KPlayerPrefs.HasKey(key))
            {
                EditorUtility.DisplayDialog("Add key", $"Key '{key}' already exists.", "OK");

                return;
            }

            CreateEntry(key, _newTypeField.value);

            _newKeyField.value = string.Empty;

            Rebuild();
        }

        private void CreateEntry(string key, string type)
        {
            switch (type)
            {
                case "Int":
                    KPlayerPrefs.SetInt(key, ((IntegerField)_newValueField).value);
                    break;

                case "Float":
                    KPlayerPrefs.SetFloat(key, ((FloatField)_newValueField).value);
                    break;

                case "String":
                    KPlayerPrefs.SetString(key, ((TextField)_newValueField).value);
                    break;

                case "Bool":
                    KPlayerPrefs.SetBool(key, ((Toggle)_newValueField).value);
                    break;

                case "Vector2":
                    KPlayerPrefs.SetVector2(key, ((Vector2Field)_newValueField).value);
                    break;

                case "Vector3":
                    KPlayerPrefs.SetVector3(key, ((Vector3Field)_newValueField).value);
                    break;
            }
        }

        private void OnSaveClicked()
        {
            KPlayerPrefs.Save();
        }

        private void OnDeleteClicked(string key)
        {
            KPlayerPrefs.Delete(key);

            Rebuild();
        }

        private void OnDeleteAllClicked()
        {
            bool confirmed = EditorUtility.DisplayDialog(
                "Delete All",
                "Remove all saved entries from the storage?",
                "Delete",
                "Cancel");

            if (confirmed == false)
                return;

            KPlayerPrefs.DeleteAll();

            Rebuild();
        }

        private static StyleSheet LoadStyleSheet()
        {
            string[] guids = AssetDatabase.FindAssets("StorageWindow t:StyleSheet");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                if (path.EndsWith("StorageWindow.uss"))
                    return AssetDatabase.LoadAssetAtPath<StyleSheet>(path);
            }

            return null;
        }

        private static string ToJson(object value)
        {
            if (value == null)
                return "null";

            try
            {
                return JsonConvert.SerializeObject(value, Formatting.Indented);
            }
            catch
            {
                return value.ToString();
            }
        }
    }
}
