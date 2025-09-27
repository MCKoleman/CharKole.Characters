using System;
using UnityEngine;

namespace CharKole.Characters
{
    public abstract class BaseCharacter<M> : MonoBehaviour
        where M : BaseCharacterMovement
    {
        public abstract BaseCharacterHealth HealthBase { get;  }
        public abstract M MovementBase { get; }
    }

    public abstract class BaseCharacter<T, D, H, M> : BaseCharacter<M>, ICharacterDataComponent<T, D>
        where T : Enum
        where D : BaseCharacterData<T>
        where H : BaseCharacterHealth, ICharacterDataComponent<T, D>
        where M : BaseCharacterMovement, ICharacterDataComponent<T, D>
    {
        [SerializeField]
        protected T type;
        [SerializeField]
        protected H health;
        [SerializeField]
        protected M movement;

        public T Type { get { return type; } }

        public H Health => health;
        public M Movement => movement;

        public override BaseCharacterHealth HealthBase => health;
        public override M MovementBase => movement;

        public abstract D GetData();

        private void Start()
        {
            health = this.GetComponent<H>();
            movement = this.GetComponent<M>();

            Init(GetData());
        }

        public void Init(D data)
        {
            Debug.Log("BaseCharacter Init");

            if (health != null)
            {
                health.Init(data);
            }
            else
            {
                Debug.LogError($"[CharKole.Characters.BaseCharacter]: Could not init {this.gameObject.name}, no Health script attached.");
            }

            if (movement != null)
            {
                movement.Init(data);
            }
            else
            {
                Debug.LogError($"[CharKole.Characters.BaseCharacter]: Could not init {this.gameObject.name}, no Movement script attached.");
            }
        }
    }
}