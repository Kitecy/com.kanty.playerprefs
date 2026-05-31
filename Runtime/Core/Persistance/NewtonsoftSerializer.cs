using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Kanty.PlayerPrefs
{
    internal class NewtonsoftSerializer : ISerializer
    {
        private readonly JsonSerializerSettings _settings = new()
        {
            Converters =
            {
                new Vector2JsonConverter(),
                new Vector3JsonConverter(),
            },
        };

        public string Serialize(Dictionary<string, object> data)
        {
            Debug.Log(JsonConvert.SerializeObject(data, _settings));
            return JsonConvert.SerializeObject(data, _settings);
        }

        public Dictionary<string, object> Deserialize(string data)
        {
            return JsonConvert.DeserializeObject<Dictionary<string, object>>(data, _settings);
        }
    }
}
