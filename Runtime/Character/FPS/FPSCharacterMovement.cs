using System;
using UnityEngine;

namespace CharKole.Characters.FPS
{
    public abstract class FPSCharacterMovement : BaseCharacterMovement
    {
        [SerializeField]
        protected Camera viewCamera;
        [SerializeField]
        protected float lookSpeed = 5.0f;

        public override Vector3 HandleMovement()
        {
            Vector3 movement = base.HandleMovement();
            
            if (!viewCamera)
            {
                return movement;
            }

            viewCamera.transform.position = rb.transform.position + movement;
            viewCamera.transform.rotation = Quaternion.Euler(lookDir.x, lookDir.y, 0);

            return movement;
        }

        public void SetMouseLookPos(Vector2 mousePos)
        {
            Vector2 newDir = new(Mathf.Clamp(lookDir.x - mousePos.y * lookSpeed, -89.9f, 89.9f), lookDir.y + mousePos.x * lookSpeed);
            this.SetLookDirection(newDir);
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
