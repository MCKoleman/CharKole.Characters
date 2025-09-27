using System;
using UnityEngine;
using CharKole.Characters;
using CharKole.GameServices;

namespace CharKole.Characters.Samples
{
    public class GameManagerService : GameService
    {
        [SerializeField]
        private GameState gameState;

        [SerializeField]
        private bool isGameFocused;

        public bool IsGameActive { get { return gameState == GameState.IN_GAME; } }
        public bool IsGameFocused { get { return isGameFocused; } }

        public override void Init()
        {
            base.Init();
            SetGameState(GameState.NONE);
            isGameFocused = Application.isFocused;

#if UNITY_EDITOR
            StartGame();
#endif
        }

        public void StartGame()
        {
            SetGameState(GameState.IN_GAME);
        }

        public void SetGameState(GameState gameState)
        {
            this.gameState = gameState;
            UpdateCursorState(gameState);
        }

        private void UpdateCursorState(GameState gameState)
        {
            switch (gameState)
            {
                case GameState.IN_GAME:
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    return;
                case GameState.NONE:
                case GameState.PAUSE_MENU:
                case GameState.MAIN_MENU:
                default:
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    return;
            }
        }

        private void OnApplicationFocus(bool focus)
        {
            isGameFocused = focus;
            if (!focus)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                UpdateCursorState(gameState);
            }
        }
    }
}
