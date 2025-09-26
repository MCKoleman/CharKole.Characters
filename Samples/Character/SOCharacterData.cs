using System;
using System.Collections.Generic;
using UnityEngine;

namespace CharKole.Characters.Samples
{
    [CreateAssetMenu(fileName = "SOCharacterData", menuName = "CharKole/Samples/Characters/SOCharacterData")]
    public class SOCharacterData : ScriptableObject
    {
        [SerializeField]
        private List<CharData> characters;

        public CharData GetData(CharType type)
        {
            foreach (CharData character in characters)
            {
                if (character.type.Equals(type))
                {
                    return character;
                }
            }
            return new CharData();
        }
    }
}
