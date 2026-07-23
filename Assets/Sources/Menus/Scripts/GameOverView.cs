// GameOverView.cs

using UnityEngine;

namespace Sources.Menus.Scripts
{
    /// <summary>
    /// View do Game Over: apenas mostra/esconde o painel.
    /// </summary>
    public class GameOverView : BaseMenu
    {
        void Awake()
        {
            if (menuPanel != null)
                menuPanel.SetActive(false);
        }

        /// <summary>
        /// Exibe o menu de Game Over.
        /// </summary>
        public void Show()
        {
            Debug.Log("GameOverView.Show() chamado, ativando painel.");
            base.Show();
        }

        /// <summary>
        /// Esconde o menu de Game Over.
        /// </summary>
        public void Hide()
        {
            base.Hide();
        }
    }
}