using System;
using UnityEngine;

namespace CharKole.Characters
{
    public static class Utils
    {
        public static T GetComponent<T>(GameObject gameObject) where T : Component
        {
            if (!gameObject.TryGetComponent<T>(out T comp))
            {
                comp = gameObject.GetComponentInChildren<T>();
            }
            return comp;
        }
    }
}
