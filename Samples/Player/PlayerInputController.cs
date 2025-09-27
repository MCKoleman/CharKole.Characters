using CharKole.Characters.FPS;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CharKole.Characters.Samples
{
    public class PlayerInputController : FPSInputController<PlayerMovement>
    {
        public void HandleInteractInput(InputAction.CallbackContext context)
        {

        }

        public void HandleAttackInput(InputAction.CallbackContext context)
        {

        }

        public override void HandleLookInput(InputAction.CallbackContext context)
        {
            if (!Services.GameManager.IsGameFocused)
            {
                return;
            }
            base.HandleLookInput(context);
        }
    }
}
