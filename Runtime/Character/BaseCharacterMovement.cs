using System;
using UnityEngine;

namespace CharKole.Characters
{
    public abstract class BaseCharacterMovement : MonoBehaviour
    {
        [SerializeField]
        protected Rigidbody rb;
        [SerializeField]
        protected Vector3 movementDir;
        [SerializeField]
        protected Vector2 lookDir;
        [SerializeField]
        protected bool isJumping;
        [SerializeField]
        protected bool isCrouching;
        [SerializeField]
        protected bool isSprinting;
        [SerializeField]
        protected float moveSpeed;

        private void FixedUpdate()
        {
            HandleMovement();
        }

        public virtual Vector3 HandleMovement()
        {
            if (rb == null) return Vector3.zero;

            Vector3 movement = GetMovement();
            rb.linearVelocity = movement;
            return movement;
        }

        public void SetMovementDirection(Vector2 dir)
        {
            movementDir = new Vector3(dir.x, 0, dir.y);
        }

        public void SetLookDirection(Vector2 dir)
        {
            lookDir = dir;
        }

        public void StartCrouch()
        {
            isCrouching = true;
        }

        public void EndCrouch()
        {
            isCrouching = false;
        }

        public void StartJump()
        {
            isJumping = true;
        }

        public void EndJump()
        {
            isJumping = false;
        }

        public void StartSprint()
        {
            isSprinting = true;
        }

        public void EndSprint()
        {
            isSprinting = false;
        }

        private Vector3 GetMovement()
        {
            return this.transform.TransformDirection(movementDir * moveSpeed);
        }

        protected Rigidbody GetRigidbody()
        {
            // If the rigidbody was set manually, don't search for it
            if (rb != null) return rb;

            // Get rigidbody on this object
            Rigidbody tempRb = GetComponent<Rigidbody>();

            // If there is no rigidbody on this object, search children
            if (tempRb == null)
            {
                tempRb = GetComponentInChildren<Rigidbody>();
            }
            return tempRb;
        }
    }

    public abstract class BaseCharacterMovement<T, D> : BaseCharacterMovement, ICharacterDataComponent<T, D>
        where T : Enum
        where D : BaseCharacterData<T>
    {
        public void Init(D charData)
        {
            this.moveSpeed = charData.moveSpeed;
            
            rb = GetRigidbody();
        }
    }
}