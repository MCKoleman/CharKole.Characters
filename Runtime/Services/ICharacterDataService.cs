using System;
using UnityEngine;

namespace CharKole.Characters
{
    public interface ICharacterDataService<T, D>
        where T : Enum
        where D : BaseCharacterData<T>
    {
        public D GetCharData(T type);
    }
}
