using NUnit.Framework;
using Sources.Menus.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace Sources.Tests
{
    public class TestStartMenuEventos
    {
        private GameObject menuPanel;
        private GameObject overlay;
        private StartMenu startMenu;
        private bool eventoDisparado;

        [SetUp]
        public void SetUp()
        {
            // Criação do painel visual
            menuPanel = new GameObject("MenuPanel");
            menuPanel.AddComponent<RectTransform>();
            menuPanel.SetActive(false);

            // Criação do overlay com RawImage
            overlay = new GameObject("Overlay");
            overlay.AddComponent<RawImage>();

            // Criação e configuração do StartMenu
            var obj = new GameObject("StartMenu");
            startMenu = obj.AddComponent<StartMenu>();

            // Injeção manual de campos privados
            typeof(BaseMenu).GetField("menuPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(startMenu, menuPanel);
            typeof(BaseMenu).GetField("bwOverlay", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(startMenu, overlay.GetComponent<RawImage>());

            // Subscreve ao evento
            StartMenu.OnStartGame += HandleStartGame;

            // Invoca manualmente Start()
            typeof(StartMenu).GetMethod("Start", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(startMenu, null);
        }

        [TearDown]
        public void TearDown()
        {
            StartMenu.OnStartGame -= HandleStartGame;

            Object.DestroyImmediate(menuPanel);
            Object.DestroyImmediate(overlay);
            Object.DestroyImmediate(startMenu.gameObject);

            Time.timeScale = 1f;
            MenuState.IsAnyMenuOpen = false;
            eventoDisparado = false;
        }

        private void HandleStartGame()
        {
            eventoDisparado = true;
        }

        [Test]
        public void Start_DeveMostrarMenuInicial()
        {
            // Confirma que o menu ficou ativo após Start()
            Assert.IsTrue(menuPanel.activeSelf, "O menu inicial devia estar visível após Start().");
        }

        [Test]
        public void OnStartAction_DeveFecharMenuEDispararEvento()
        {
            // Simula o estado ativo do menu
            menuPanel.SetActive(true);

            // Chama a ação de início (como se fosse Enter)
            startMenu.OnStartAction();

            // Verificações
            Assert.IsFalse(menuPanel.activeSelf, "O menu devia ter sido escondido por OnStartAction().");
            Assert.IsTrue(eventoDisparado, "O evento OnStartGame devia ter sido disparado.");
        }
    }
}