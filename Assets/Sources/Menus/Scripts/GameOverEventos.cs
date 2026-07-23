// GameOverModel.cs

using System;
using UnityEngine;

namespace Sources.Menus.Scripts
{
    /// <summary>
    /// Modelo do estado de Game Over: expõe eventos de game over e restart.
    /// </summary>
    public class GameOverModel : MonoBehaviour
    {
        public event Action OnGameOver;
        public event Action OnRestart;

        private bool _isGameOver = false;
        public bool IsGameOver => _isGameOver;

        /// <summary>
        /// Deve ser chamado quando o coelho realmente “morreu”.
        /// </summary>
        public void MarcarGameOver()
        {
            if (_isGameOver) return;
            _isGameOver = true;
            OnGameOver?.Invoke();
        }

        /// <summary>
        /// Deve ser chamado para reiniciar o jogo (apertar ENTER).
        /// </summary>
        public void MarcarRestart()
        {
            if (!_isGameOver) return;
            _isGameOver = false;
            OnRestart?.Invoke();
        }
    }
}