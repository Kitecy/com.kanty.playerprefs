using System.Collections.Generic;
using UnityEngine;

namespace Kanty.PlayerPrefs
{
    internal interface ISerializer
    {
        string Serialize(Dictionary<string, object> data);
        
        Dictionary<string, object> Deserialize(string data);
    }
}
