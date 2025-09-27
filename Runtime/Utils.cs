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

        public static float ClampXRotation(float value)
        {
            if (value >= 180.0f)
            {
                value -= 360.0f;
            }
            else if (value < -180.0f)
            {
                value += 360.0f;
            }

            return Mathf.Clamp(value, -89.999f, 89.999f);
        }
    }
}
