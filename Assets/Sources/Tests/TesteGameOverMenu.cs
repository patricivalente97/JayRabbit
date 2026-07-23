using NUnit.Framework;
using Sources.Menus.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace Sources.Tests
{
    public class TesteGameOverMenu
    {
        private GameObject menuPanel;       // Representa o painel do menu de Game Over
        private GameObject overlay;         // Representa o overlay usado pelo BaseMenu
        private GameOverView gameOverView;  // Instância da classe que gere a interface de Game Over

        [SetUp]
        public void SetUp()
        {
            // Criação do painel simulado com componente necessário
            menuPanel = new GameObject("MenuPanel");
            menuPanel.AddComponent<RectTransform>();
            menuPanel.SetActive(false); // começa desativado

            // Criação do overlay com componente RawImage
            overlay = new GameObject("Overlay");
            overlay.AddComponent<RawImage>();

            // Criação do objeto com GameOverView
            var obj = new GameObject("GameOverView");
            gameOverView = obj.AddComponent<GameOverView>();

            // Injeção manual dos campos privados herdados de BaseMenu
            typeof(BaseMenu).GetField("menuPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(gameOverView, menuPanel);
            typeof(BaseMenu).GetField("bwOverlay", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(gameOverView, overlay.GetComponent<RawImage>());

            // Chamada ao método Awake() manualmente
            typeof(GameOverView).GetMethod("Awake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(gameOverView, null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(menuPanel);
            Object.DestroyImmediate(overlay);
            Object.DestroyImmediate(gameOverView.gameObject);

            Time.timeScale = 1f;
            MenuState.IsAnyMenuOpen = false;
        }

        [Test]
        public void Menu_DeveComecarDesativado()
        {
            // Verifica se o painel começa desativado
            Assert.IsFalse(menuPanel.activeSelf, "O menu de Game Over devia começar desativado.");
        }

        [Test]
        public void Show_DeveAtivarPainel()
        {
            // Chama Show() e verifica se o painel foi ativado
            gameOverView.Show();
            Assert.IsTrue(menuPanel.activeSelf, "Show() não ativou o painel do menu.");
        }

        [Test]
        public void Hide_DeveDesativarPainel()
        {
            // Ativa manualmente e depois chama Hide()
            menuPanel.SetActive(true);
            gameOverView.Hide();
            Assert.IsFalse(menuPanel.activeSelf, "Hide() não desativou o painel do menu.");
        }
    }
}