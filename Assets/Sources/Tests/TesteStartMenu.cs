using NUnit.Framework;
using Sources.Menus.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace Sources.Tests
{
    public class TesteStartMenu
    {
        // Objetos de interface simulados
        private GameObject menuPanel;        // Painel visual do menu inicial
        private GameObject overlay;          // Overlay usado pelo BaseMenu
        private StartMenu startMenu;         // Instância do menu inicial a testar

        // Variável de controlo para saber se o evento foi disparado
        private bool eventoDisparado;

        [SetUp]
        public void SetUp()
        {
            // Criação do painel com RectTransform (necessário pelo BaseMenu)
            menuPanel = new GameObject("MenuPanel");
            menuPanel.AddComponent<RectTransform>();
            menuPanel.SetActive(false); // começa desativado

            // Criação do overlay com componente RawImage (necessário pelo BaseMenu)
            overlay = new GameObject("Overlay");
            overlay.AddComponent<RawImage>();

            // Criação do objeto principal com o componente StartMenu
            var obj = new GameObject("StartMenu");
            startMenu = obj.AddComponent<StartMenu>();

            // Injetar os campos herdados privados de BaseMenu via reflexão
            typeof(BaseMenu).GetField("menuPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(startMenu, menuPanel);
            typeof(BaseMenu).GetField("bwOverlay", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(startMenu, overlay.GetComponent<RawImage>());

            // Subscreve ao evento para verificar se é disparado
            StartMenu.OnStartGame += HandleStartGame;

            // Invoca manualmente o método Start(), visto que em Edit Mode não é chamado automaticamente
            typeof(StartMenu).GetMethod("Start", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(startMenu, null);
        }

        [TearDown]
        public void TearDown()
        {
            // Remove a subscrição do evento para evitar conflitos entre testes
            StartMenu.OnStartGame -= HandleStartGame;

            // Destruição dos objetos criados após o teste
            Object.DestroyImmediate(menuPanel);
            Object.DestroyImmediate(overlay);
            Object.DestroyImmediate(startMenu.gameObject);

            // Reset do tempo e do estado global do menu
            Time.timeScale = 1f;
            MenuState.IsAnyMenuOpen = false;
            eventoDisparado = false;
        }

        // Método auxiliar chamado quando o evento OnStartGame é disparado
        private void HandleStartGame()
        {
            eventoDisparado = true;
        }

        [Test]
        public void Start_DeveAtivarMenu()
        {
            // Verifica se o painel foi ativado ao iniciar o menu
            Assert.IsTrue(menuPanel.activeSelf, "O menu inicial devia estar ativo após Start().");
        }

        [Test]
        public void OnStartAction_DeveFecharMenuEDispararEvento()
        {
            // Ativa o menu manualmente antes de chamar a ação
            menuPanel.SetActive(true);

            // Chama o método que deve esconder o menu e disparar o evento de início do jogo
            startMenu.OnStartAction();

            // Verifica se o painel foi desativado
            Assert.IsFalse(menuPanel.activeSelf, "O menu devia ter sido escondido por OnStartAction().");

            // Verifica se o evento foi realmente disparado
            Assert.IsTrue(eventoDisparado, "O evento OnStartGame devia ter sido disparado.");
        }
    }
}