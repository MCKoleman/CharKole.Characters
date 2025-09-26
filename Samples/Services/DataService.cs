using CharKole.GameServices;
using System;
using UnityEngine;

namespace CharKole.Characters.Samples
{
    public class DataService : GameService, ICharacterDataService<CharType, CharData>
    {
        [SerializeField]
        private SOCharacterData charData;

        public CharData GetCharData(CharType type)
        {
            return charData.GetData(type);
        }
    }
}
