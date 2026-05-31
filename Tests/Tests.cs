using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Kanty.PlayerPrefs.Tests
{
    public class Tests
    {
        [SetUp]
        public void ClearStorageBeforeEachTest()
        {
            KPlayerPrefs.DeleteAll();
        }

        #region HasKey tests
        [Test]
        public void HasKey_WhenKeyMissing_ReturnsFalse()
        {
            Assert.IsFalse(KPlayerPrefs.HasKey("missing"));
        }

        [Test]
        public void HasKey_AfterSet_ReturnsTrue()
        {
            KPlayerPrefs.SetInt("present", 1);

            Assert.IsTrue(KPlayerPrefs.HasKey("present"));
        }
        #endregion

        #region Int tests
        [TestCase("intKey", 5)]
        [TestCase("intKeyNegative", -123)]
        [TestCase("intKeyZero", 0)]
        public void SetInt_ThenGetInt_ReturnsStoredValue(string key, int value)
        {
            KPlayerPrefs.SetInt(key, value);

            Assert.AreEqual(value, KPlayerPrefs.GetInt(key));
        }

        [Test]
        public void GetInt_WhenKeyMissing_ReturnsZero()
        {
            Assert.AreEqual(0, KPlayerPrefs.GetInt("missingInt"));
        }

        [Test]
        public void SetInt_Overwrite_ReturnsLatestValue()
        {
            KPlayerPrefs.SetInt("intOverwrite", 1);
            KPlayerPrefs.SetInt("intOverwrite", 42);

            Assert.AreEqual(42, KPlayerPrefs.GetInt("intOverwrite"));
        }

        [Test]
        public void SetIntRange_ThenGetIntRange_ReturnsAllStoredValues()
        {
            Dictionary<string, int> saves = new()
            {
                { "a", 1 },
                { "b", 2 },
                { "c", 3 },
            };

            KPlayerPrefs.SetIntRange(saves);

            IReadOnlyDictionary<string, int> result = KPlayerPrefs.GetIntRange(new[] { "a", "b", "c" });

            Assert.AreEqual(1, result["a"]);
            Assert.AreEqual(2, result["b"]);
            Assert.AreEqual(3, result["c"]);
        }
        #endregion

        #region Float tests
        [TestCase("floatKey", 5.5f)]
        [TestCase("floatKeyNegative", -0.25f)]
        public void SetFloat_ThenGetFloat_ReturnsStoredValue(string key, float value)
        {
            KPlayerPrefs.SetFloat(key, value);

            Assert.AreEqual(value, KPlayerPrefs.GetFloat(key));
        }

        [Test]
        public void GetFloat_WhenKeyMissing_ReturnsZero()
        {
            Assert.AreEqual(0f, KPlayerPrefs.GetFloat("missingFloat"));
        }

        [Test]
        public void SetFloatRange_ThenGetFloatRange_ReturnsAllStoredValues()
        {
            Dictionary<string, float> saves = new()
            {
                { "x", 1.1f },
                { "y", 2.2f },
            };

            KPlayerPrefs.SetFloatRange(saves);

            IReadOnlyDictionary<string, float> result = KPlayerPrefs.GetFloatRange(new[] { "x", "y" });

            Assert.AreEqual(1.1f, result["x"]);
            Assert.AreEqual(2.2f, result["y"]);
        }
        #endregion

        #region String tests
        [TestCase("stringKey", "hello world")]
        [TestCase("stringKeyEmpty", "")]
        public void SetString_ThenGetString_ReturnsStoredValue(string key, string value)
        {
            KPlayerPrefs.SetString(key, value);

            Assert.AreEqual(value, KPlayerPrefs.GetString(key));
        }

        [Test]
        public void GetString_WhenKeyMissing_ReturnsEmptyString()
        {
            Assert.AreEqual(string.Empty, KPlayerPrefs.GetString("missingString"));
        }

        [Test]
        public void SetStringRange_ThenGetStringRange_ReturnsAllStoredValues()
        {
            Dictionary<string, string> saves = new()
            {
                { "first", "one" },
                { "second", "two" },
            };

            KPlayerPrefs.SetStringRange(saves);

            IReadOnlyDictionary<string, string> result = KPlayerPrefs.GetStringRange(new[] { "first", "second" });

            Assert.AreEqual("one", result["first"]);
            Assert.AreEqual("two", result["second"]);
        }
        #endregion

        #region Bool tests
        [TestCase("boolKeyTrue", true)]
        [TestCase("boolKeyFalse", false)]
        public void SetBool_ThenGetBool_ReturnsStoredValue(string key, bool value)
        {
            KPlayerPrefs.SetBool(key, value);

            Assert.AreEqual(value, KPlayerPrefs.GetBool(key));
        }

        [Test]
        public void GetBool_WhenKeyMissing_ReturnsFalse()
        {
            Assert.IsFalse(KPlayerPrefs.GetBool("missingBool"));
        }

        [Test]
        public void SetBoolRange_ThenGetBoolRange_ReturnsAllStoredValues()
        {
            Dictionary<string, bool> saves = new()
            {
                { "on", true },
                { "off", false },
            };

            KPlayerPrefs.SetBoolRange(saves);

            IReadOnlyDictionary<string, bool> result = KPlayerPrefs.GetBoolRange(new[] { "on", "off" });

            Assert.IsTrue(result["on"]);
            Assert.IsFalse(result["off"]);
        }
        #endregion

        #region Vector2 tests
        [Test]
        public void SetVector2_ThenGetVector2_ReturnsStoredValue()
        {
            Vector2 value = new(1.5f, -2.5f);

            KPlayerPrefs.SetVector2("vec2Key", value);

            Assert.AreEqual(value, KPlayerPrefs.GetVector2("vec2Key"));
        }

        [Test]
        public void GetVector2_WhenKeyMissing_ReturnsZero()
        {
            Assert.AreEqual(Vector2.zero, KPlayerPrefs.GetVector2("missingVec2"));
        }

        [Test]
        public void SetVector2Range_ThenGetVector2Range_ReturnsAllStoredValues()
        {
            Dictionary<string, Vector2> saves = new()
            {
                { "p1", new Vector2(1f, 2f) },
                { "p2", new Vector2(3f, 4f) },
            };

            KPlayerPrefs.SetVector2Range(saves);

            IReadOnlyDictionary<string, Vector2> result = KPlayerPrefs.GetVector2Range(new[] { "p1", "p2" });

            Assert.AreEqual(new Vector2(1f, 2f), result["p1"]);
            Assert.AreEqual(new Vector2(3f, 4f), result["p2"]);
        }
        #endregion

        #region Vector3 tests
        [Test]
        public void SetVector3_ThenGetVector3_ReturnsStoredValue()
        {
            Vector3 value = new(1.5f, -2.5f, 3.5f);

            KPlayerPrefs.SetVector3("vec3Key", value);

            Assert.AreEqual(value, KPlayerPrefs.GetVector3("vec3Key"));
        }

        [Test]
        public void GetVector3_WhenKeyMissing_ReturnsZero()
        {
            Assert.AreEqual(Vector3.zero, KPlayerPrefs.GetVector3("missingVec3"));
        }

        [Test]
        public void SetVector3Range_ThenGetVector3Range_ReturnsAllStoredValues()
        {
            Dictionary<string, Vector3> saves = new()
            {
                { "p1", new Vector3(1f, 2f, 3f) },
                { "p2", new Vector3(4f, 5f, 6f) },
            };

            KPlayerPrefs.SetVector3Range(saves);

            IReadOnlyDictionary<string, Vector3> result = KPlayerPrefs.GetVector3Range(new[] { "p1", "p2" });

            Assert.AreEqual(new Vector3(1f, 2f, 3f), result["p1"]);
            Assert.AreEqual(new Vector3(4f, 5f, 6f), result["p2"]);
        }
        #endregion

        #region Generic Set/Get tests
        [Test]
        public void SetGeneric_ThenGetGeneric_ReturnsStoredValue()
        {
            KPlayerPrefs.Set("genericKey", 12345L);

            Assert.AreEqual(12345L, KPlayerPrefs.Get<long>("genericKey"));
        }

        [Test]
        public void GetGeneric_WhenKeyMissing_ReturnsDefault()
        {
            Assert.AreEqual(0L, KPlayerPrefs.Get<long>("missingGeneric"));
        }

        [Test]
        public void GetGeneric_WhenTypeMismatch_ReturnsDefault()
        {
            KPlayerPrefs.SetInt("typeMismatch", 5);

            Assert.AreEqual(default(Vector3), KPlayerPrefs.Get<Vector3>("typeMismatch"));
        }

        [Test]
        public void SetRange_ThenGetRange_ReturnsAllStoredValues()
        {
            Dictionary<string, long> saves = new()
            {
                { "l1", 100L },
                { "l2", 200L },
            };

            KPlayerPrefs.SetRange(saves);

            Dictionary<string, long> result = KPlayerPrefs.GetRange<long>(new[] { "l1", "l2" });

            Assert.AreEqual(100L, result["l1"]);
            Assert.AreEqual(200L, result["l2"]);
        }
        #endregion

        #region GetAll tests
        [Test]
        public void GetAll_ReturnsEverythingStored()
        {
            KPlayerPrefs.SetInt("i", 1);
            KPlayerPrefs.SetString("s", "value");

            IReadOnlyDictionary<string, object> all = KPlayerPrefs.GetAll();

            Assert.AreEqual(2, all.Count);
            Assert.AreEqual(1, all["i"]);
            Assert.AreEqual("value", all["s"]);
        }
        #endregion

        #region Delete tests
        [Test]
        public void Delete_RemovesOnlyTheGivenKey()
        {
            KPlayerPrefs.SetInt("keep", 1);
            KPlayerPrefs.SetInt("remove", 2);

            KPlayerPrefs.Delete("remove");

            Assert.IsTrue(KPlayerPrefs.HasKey("keep"));
            Assert.IsFalse(KPlayerPrefs.HasKey("remove"));
        }

        [Test]
        public void DeleteRange_RemovesAllGivenKeys()
        {
            KPlayerPrefs.SetInt("a", 1);
            KPlayerPrefs.SetInt("b", 2);
            KPlayerPrefs.SetInt("c", 3);

            KPlayerPrefs.DeleteRange("a", "b");

            Assert.IsFalse(KPlayerPrefs.HasKey("a"));
            Assert.IsFalse(KPlayerPrefs.HasKey("b"));
            Assert.IsTrue(KPlayerPrefs.HasKey("c"));
        }

        [Test]
        public void DeleteAll_RemovesEverything()
        {
            KPlayerPrefs.SetInt("a", 1);
            KPlayerPrefs.SetString("b", "two");

            KPlayerPrefs.DeleteAll();

            Assert.AreEqual(0, KPlayerPrefs.GetAll().Count);
        }
        #endregion

        #region Extension tests
        [Test]
        public void IntSaveExtension_StoresValue()
        {
            42.Save("extInt");

            Assert.AreEqual(42, KPlayerPrefs.GetInt("extInt"));
        }

        [Test]
        public void StringSaveExtension_StoresValue()
        {
            "extValue".Save("extString");

            Assert.AreEqual("extValue", KPlayerPrefs.GetString("extString"));
        }

        [Test]
        public void IntArraySaveExtension_StoresValuesByMatchingKeys()
        {
            int[] values = { 10, 20, 30 };
            string[] keys = { "k0", "k1", "k2" };

            values.Save(keys);

            Assert.AreEqual(10, KPlayerPrefs.GetInt("k0"));
            Assert.AreEqual(20, KPlayerPrefs.GetInt("k1"));
            Assert.AreEqual(30, KPlayerPrefs.GetInt("k2"));
        }
        #endregion
    }
}
