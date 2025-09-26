using System;
using UnityEngine;
using CharKole.Characters;

namespace CharKole.Characters.Samples
{
    public class Character<H, M> : BaseCharacter<CharType, CharData, H, M>
        where H : BaseCharacterHealth, ICharacterDataComponent<CharType, CharData>
        where M : BaseCharacterMovement, ICharacterDataComponent<CharType, CharData>
    {
        public override CharData GetData()
        {
            return Services.Data.GetCharData(type);
        }
    }
}
