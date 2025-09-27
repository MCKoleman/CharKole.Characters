using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CharKole.Characters.FPS
{
    public abstract class FPSInputController<M> : MonoBehaviour
        where M : FPSCharacterMovement
    {
        [SerializeField]
        protected BaseCharacter<M> character;

        protected void Awake()
        {
            if (character == null)
            {
                character = this.GetComponent<BaseCharacter<M>>();
            }

            if (character == null)
            {
                Debug.LogError($"[CharKole.Characters.FPS.FPSInputController]: {this.gameObject.name} does not have a Character script attached.");
            }
        }

        public virtual void HandleMoveInput(InputAction.CallbackContext context)
        {
            character.MovementBase.SetMovementDirection(context.ReadValue<Vector2>());
        }

        public virtual void HandleLookInput(InputAction.CallbackContext context)
        {
            character.MovementBase.SetLookDelta(context.ReadValue<Vector2>());
        }

        public virtual void HandleCrouchInput(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                character.MovementBase.StartCrouch();
            }
            else if (context.canceled)
            {
                character.MovementBase.EndCrouch();
            }
        }

        public virtual void HandleJumpInput(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                character.MovementBase.StartJump();
            }
            else if (context.canceled)
            {
                character.MovementBase.EndJump();
            }
        }

        public virtual void HandleSprintInput(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                character.MovementBase.StartSprint();
            }
            else if (context.canceled)
            {
                character.MovementBase.EndSprint();
            }
        }
    }
}