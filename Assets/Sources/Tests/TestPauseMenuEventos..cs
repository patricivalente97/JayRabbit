using NUnit.Framework;
using Sources.Menus.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace Sources.Tests
{
    public class TestPauseMenuEventos
    {
        // Objetos do Unity simulados
        private GameObject obj;
        private GameObject painel;
        private GameObject imagemAviso;
        private GameObject bwOverlayObj;
        private GameObject menuPanelObj;

        // Instâncias das classes reais do sistema de pausa
        private PauseMenu pauseMenu;
        private PauseModel model;

        [SetUp]
        public void SetUp()
        {
            // Criação do objeto principal com o componente PauseMenu (MonoBehaviour)
            obj = new GameObject("PauseMenuObject");
            pauseMenu = obj.AddComponent<PauseMenu>();

            // Criação do painel de pausa (UI)
            painel = new GameObject("PainelPauseMenu");
            painel.SetActive(false); // começa desativado

            // Criação da imagem de aviso para simular mensagens de erro
            imagemAviso = new GameObject("ImagemAviso");
            imagemAviso.SetActive(false); // começa desativada

            // Criação da overlay em preto e branco usada pelo BaseMenu
            bwOverlayObj = new GameObject("Overlay");
            bwOverlayObj.AddComponent<RawImage>(); // componente necessário

            // Criação do painel principal com RectTransform
            menuPanelObj = new GameObject("MenuPanel");
            menuPanelObj.AddComponent<RectTransform>(); // necessário para posicionamento no BaseMenu

            // Injeção dos campos privados via reflexão
            typeof(PauseMenu).GetField("pauseMenuImg", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(pauseMenu, painel);

            typeof(PauseMenu).GetField("imagemAviso", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(pauseMenu, imagemAviso);

            typeof(BaseMenu).GetField("bwOverlay", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(pauseMenu, bwOverlayObj.GetComponent<RawImage>());

            typeof(BaseMenu).GetField("menuPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(pauseMenu, menuPanelObj);

            // Chamada manual ao método Awake() já que em Edit Mode ele não é invocado automaticamente
            typeof(PauseMenu).GetMethod("Awake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(pauseMenu, null);

            // Obtenção do modelo (PauseModel) usado pelo PauseMenu
            model = typeof(PauseMenu).GetField("model", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.GetValue(pauseMenu) as PauseModel;
        }

        [TearDown]
        public void TearDown()
        {
            // Destruição de todos os objetos criados após cada teste
            Object.DestroyImmediate(painel);
            Object.DestroyImmediate(imagemAviso);
            Object.DestroyImmediate(bwOverlayObj);
            Object.DestroyImmediate(menuPanelObj);
            Object.DestroyImmediate(obj);

            // Restaura o estado do tempo e do menu global após cada teste
            Time.timeScale = 1f;
            MenuState.IsAnyMenuOpen = false;
        }

        [Test]
        public void OnPausa_DeveMostrarMenuEPausarTempo()
        {
            // Simula chamada ao método Pausar do modelo
            model?.Pausar();

            // Verifica se o painel está visível, o tempo parado, e o menu marcado como aberto
            Assert.IsTrue(painel.activeSelf, "Painel devia estar ativo após OnPausa.");
            Assert.AreEqual(0f, Time.timeScale, "O tempo devia estar pausado (0).");
            Assert.IsTrue(MenuState.IsAnyMenuOpen, "MenuState devia estar ativo.");
        }

        [Test]
        public void OnRetomar_DeveEsconderMenuERetomarTempo()
        {
            // Simula a pausa e depois o retomar
            model?.Pausar();
            model?.Retomar();

            // Verifica se o painel foi escondido, o tempo retomado e o menu desmarcado
            Assert.IsFalse(painel.activeSelf, "Painel devia estar inativo após OnRetomar.");
            Assert.AreEqual(1f, Time.timeScale, "O tempo devia estar retomado (1).");
            Assert.IsFalse(MenuState.IsAnyMenuOpen, "MenuState devia estar desativado.");
        }

        [Test]
        public void OnErroPausa_DeveMostrarImagemAviso()
        {
            // Simula 5 inputs errados, o que deve disparar o erro de pausa
            for (int i = 0; i < 5; i++)
            {
                model?.VerificarInputErrado(true);
            }

            // Verifica se a imagem de aviso ficou visível
            Assert.IsTrue(imagemAviso.activeSelf, "Imagem de aviso devia estar ativa após erro.");
        }
    }
}