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
        protected Vector3 lookDir;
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
            HandleLook();
            HandleMovement();
        }

        protected virtual Vector3 HandleMovement()
        {
            if (!rb)
            {
                return Vector3.zero;
            }

            Vector3 movement = GetMovement();
            rb.linearVelocity = movement;
            return movement;
        }

        protected virtual void HandleLook()
        {

        }

        public void SetMovementDirection(Vector3 dir)
        {
            movementDir = new Vector3(dir.x, 0.0f, dir.y);
        }

        public void SetLookDirection(Vector3 dir)
        {
            lookDir = new Vector3(Utils.ClampXRotation(dir.x), dir.y, 0.0f);
        }

        public virtual void StartCrouch()
        {
            isCrouching = true;
        }

        public virtual void EndCrouch()
        {
            isCrouching = false;
        }

        public virtual void StartJump()
        {
            isJumping = true;
        }

        public virtual void EndJump()
        {
            isJumping = false;
        }

        public virtual void StartSprint()
        {
            isSprinting = true;
        }

        public virtual void EndSprint()
        {
            isSprinting = false;
        }

        protected virtual Vector3 GetMovement()
        {
            return this.transform.TransformDirection(movementDir.normalized * moveSpeed);
        }
    }

    public abstract class BaseCharacterMovement<T, D> : BaseCharacterMovement, ICharacterDataComponent<T, D>
        where T : Enum
        where D : BaseCharacterData<T>
    {
        public void Init(D charData)
        {
            this.moveSpeed = charData.moveSpeed;
            
            if (rb == null)
            {
                rb = Utils.GetComponent<Rigidbody>(this.gameObject);
            }
        }
    }
}