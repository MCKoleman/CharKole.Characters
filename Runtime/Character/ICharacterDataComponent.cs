using System;
using UnityEngine;

namespace CharKole.Characters
{
    public interface ICharacterDataComponent<T, D>
        where T : Enum
        where D : BaseCharacterData<T>
    {
        public void Init(D data);
    }
}
