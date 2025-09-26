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

        public void HandleMoveInput(InputAction.CallbackContext context)
        {
            character.MovementBase.SetMovementDirection(context.ReadValue<Vector2>());
        }

        public void HandleLookInput(InputAction.CallbackContext context)
        {
            character.MovementBase.SetMouseLookPos(context.ReadValue<Vector2>());
        }

        public void HandleInteractInput(InputAction.CallbackContext context)
        {

        }

        public void HandleAttackInput(InputAction.CallbackContext context)
        {

        }

        public void HandleCrouchInput(InputAction.CallbackContext context)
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

        public void HandleJumpInput(InputAction.CallbackContext context)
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

        public void HandleSprintInput(InputAction.CallbackContext context)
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