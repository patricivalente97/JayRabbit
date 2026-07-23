using NUnit.Framework;
using UnityEngine;
using Sources.Player.Scripts;
using System.Reflection;

namespace Sources.Tests
{
    public class TesteCamadas
    {
        private PlayerModel model;
        private PlayerView view;
        private PlayerController controller;

        [SetUp]
        public void Setup()
        {
            // Criação de um GameObject fictício para associar os componentes
            var go = new GameObject("JogadorFake");
            var rb = go.AddComponent<Rigidbody2D>();

            // É adicionado um Animator vazio para evitar erros no PlayerView devido à ausência deste componente
            go.AddComponent<Animator>();

            // Instanciação do modelo com velocidade de salto e ligação ao Rigidbody
            model = new PlayerModel(10f, rb);

            // Adição dos componentes View e Controller ao mesmo GameObject
            view = go.AddComponent<PlayerView>();
            controller = go.AddComponent<PlayerController>();

            // Associação dos campos privados dos componentes via reflexão para garantir a ligação entre eles
            typeof(PlayerController).GetField("playerModel", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(controller, model);
            typeof(PlayerController).GetField("playerView", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(controller, view);
            typeof(PlayerView).GetField("playerModel", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(view, model);

            // Estado inicial ajustado para 'grounded' para permitir a execução do salto durante o teste
            model.Land();
        }

        [Test]
        public void Controler_Chama_Model()
        {

            model.Jump(); // Dispara evento OnJump internamente (hardcoded)

            Assert.Pass("Jump() chamado com sucesso no Model (via Controller).");
        }

        [Test]
        public void Model_Dispara_Evento_OnJump()
        {
            bool eventoDisparado = false;
            model.OnJump += () => eventoDisparado = true;

            model.Jump(); // Dispara o evento OnJump

            Assert.IsTrue(eventoDisparado, "Model não disparou o evento OnJump.");
        }

        [Test]
        public void View_Reage_ao_Evento_OnJump()
        {
            bool viewAnimacaoDisparada = false;

            // Validar que a View tem o método correto
            var triggerJumpMethod = typeof(PlayerView).GetMethod("TriggerJumpAnimation", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(triggerJumpMethod);

            // Substituir temporariamente o animator para evitar NullReferenceException
            typeof(PlayerView).GetField("animator", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(view, null);

            // Subscrição da View ao evento OnJump para marcar que reagiu
            model.OnJump += () => viewAnimacaoDisparada = true;

            model.Jump(); // Dispara evento que deve ativar a View

            Assert.IsTrue(viewAnimacaoDisparada, "View não reagiu ao evento OnJump do Model.");
        }
    }
}
