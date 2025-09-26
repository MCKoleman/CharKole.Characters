using System;
using UnityEngine;

namespace CharKole.Characters
{
    [System.Serializable]
    public class BaseCharacterData<T>
        where T : Enum
    {
        public string name;
        public T type;
        public GameObject prefab;
        public float moveSpeed;
        public float maxHealth;
    }
}