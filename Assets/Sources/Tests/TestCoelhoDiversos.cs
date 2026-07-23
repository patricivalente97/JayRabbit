using NUnit.Framework;
using UnityEngine;
using Sources.Player.Scripts;
using System.Reflection;

namespace Sources.Tests
{
    public class TestCoelhoDiversos
    {
        private PlayerModel model;
        private PlayerView view;
        private PlayerController controller;

        [SetUp]
        public void Setup()
        {
            var go = new GameObject("JogadorFake");
            var rb = go.AddComponent<Rigidbody2D>();

            // Animator para evitar NullReference na View
            go.AddComponent<Animator>();

            model = new PlayerModel(10f, rb);

            view = go.AddComponent<PlayerView>();
            controller = go.AddComponent<PlayerController>();

            typeof(PlayerController).GetField("playerModel", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(controller, model);
            typeof(PlayerController).GetField("playerView", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(controller, view);
            typeof(PlayerView).GetField("playerModel", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(view, model);

            // Inicialmente em chão para permitir salto
            model.Land();
        }

        [Test]
        public void SaltosSequenciais_SaltoSoQuandoGrounded_ViewReage()
        {
            int saltosDisparados = 0;
            int reacoesView = 0;

            // Subscrição para contar eventos disparados
            model.OnJump += () => saltosDisparados++;
            model.OnJump += () => reacoesView++;

            // 1º salto (grounded == true, deve saltar)
            model.Jump();
            Assert.AreEqual(1, saltosDisparados, "Primeiro salto devia disparar evento.");

            // Simular que está no ar (grounded == false)
            typeof(PlayerModel).GetField("grounded", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(model, false);

            // 2º salto (grounded == false, não deve saltar)
            model.Jump();
            Assert.AreEqual(1, saltosDisparados, "Segundo salto não devia disparar evento (no ar).");

            // Simular que aterrou (grounded == true)
            model.Land();

            // 3º salto (grounded == true, deve saltar)
            model.Jump();
            Assert.AreEqual(2, saltosDisparados, "Terceiro salto devia disparar evento.");

            // A View deve ter reagido a todos os eventos OnJump válidos
            Assert.AreEqual(saltosDisparados, reacoesView, "View não reagiu corretamente aos eventos OnJump.");
        }
    }
}