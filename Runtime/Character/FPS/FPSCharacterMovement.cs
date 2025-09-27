using System;
using UnityEngine;

namespace CharKole.Characters.FPS
{
    public abstract class FPSCharacterMovement : BaseCharacterMovement
    {
        [SerializeField]
        protected Camera viewCamera;
        [SerializeField]
        protected Vector3 lookDelta;
        [SerializeField]
        protected float lookSpeedX = 5.0f;
        [SerializeField]
        protected float lookSpeedY = 20.0f;

        protected override Vector3 HandleMovement()
        {
            return base.HandleMovement();
        }

        protected override void HandleLook()
        {
            base.HandleLook();

            if (!viewCamera)
            {
                return;
            }

            SetLookDirection(viewCamera.transform.localEulerAngles + lookDelta * Time.fixedDeltaTime);
            viewCamera.transform.localEulerAngles = lookDir;
        }

        protected override Vector3 GetMovement()
        {
            Vector3 movement = viewCamera.transform.forward * movementDir.z + viewCamera.transform.right * movementDir.x;
            movement.y = 0.0f;
            movement = movement.normalized * moveSpeed;
            return this.transform.TransformDirection(movement);
        }

        public void SetLookDelta(Vector2 inputDelta)
        {
            lookDelta = new(-inputDelta.y * lookSpeedY, inputDelta.x * lookSpeedX, 0.0f);
        }
    }

    public abstract class FPSCharacterMovement<T, D> : FPSCharacterMovement, ICharacterDataComponent<T, D>
        where T : Enum
        where D : BaseCharacterData<T>
    {
        public void Init(D charData)
        {
            Debug.Log($"[FPSCharacterMovement]: Init");
            this.moveSpeed = charData.moveSpeed;

            if (!rb)
            {
                rb = Utils.GetComponent<Rigidbody>(this.gameObject);
            }

            // Only search for a camera if it wasn't explicitly defined
            if (!viewCamera)
            {
                viewCamera = Utils.GetComponent<Camera>(this.gameObject);
            }
        }
    }
}
