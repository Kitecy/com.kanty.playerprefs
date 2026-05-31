using System;
using UnityEngine;

namespace Kanty.PlayerPrefs
{
    public class KPlayerPrefsComponent : MonoBehaviour
    {
        private void OnApplicationQuit()
        {
            KPlayerPrefs.Save();
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
                KPlayerPrefs.Save();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus == false)
                KPlayerPrefs.Save();
        }
    }
}