using System;
using UnityEngine;

namespace CharKole.Characters
{
    public abstract class BaseCharacterHealth : MonoBehaviour
    {
        [SerializeField]
        private float curHealth;
        [SerializeField]
        private float maxHealth;
        [SerializeField]
        private bool isDead;

        public delegate void DeathEvent();
        public static event DeathEvent OnDeath;

        public float Health
        {
            get { return curHealth; }
            protected set { curHealth = Mathf.Clamp(value, 0.0f, maxHealth); }
        }

        public float MaxHealth
        {
            get { return maxHealth; }
            protected set { maxHealth = value; }
        }

        public float HealthPercent
        {
            get { return Health / Mathf.Max(MaxHealth, 1.0f); }
        }

        public bool IsDead
        {
            get { return isDead; }
            protected set { isDead = value; }
        }

        public float TakeDamage(float amount)
        {
            Health -= amount;
            if (Health <= 0.0f && !isDead)
            {
                HandleDeath();
            }
            return Health;
        }

        public float Heal(float amount)
        {
            Health += amount;
            return Health;
        }

        public float SetHealth(float amount)
        {
            Health = amount;
            return Health;
        }

        public void HandleReset()
        {
            Health = MaxHealth;
            IsDead = false;
        }

        protected virtual void HandleDeath()
        {
            IsDead = true;
            OnDeath?.Invoke();
        }
    }

    public abstract class BaseCharacterHealth<T, D> : BaseCharacterHealth, ICharacterDataComponent<T, D>
        where T : Enum
        where D : BaseCharacterData<T>
    {
        public void Init(D charData)
        {
            MaxHealth = charData.maxHealth;
            HandleReset();
        }
    }
}