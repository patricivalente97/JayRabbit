using NUnit.Framework;
using Sources.Player.Scripts;
using UnityEngine;

namespace Sources.Tests
{
    public class TestPlayerEventos
    {
        private Rigidbody2D mockRigidbody;
        private GameObject dummyObject;
        private PlayerModel model;
        private bool jumpDisparado;
        private bool landDisparado;

        [SetUp]
        public void SetUp()
        {
            // Criação de um GameObject com Rigidbody2D para testes
            dummyObject = new GameObject("JogadorFake");
            mockRigidbody = dummyObject.AddComponent<Rigidbody2D>();

            // Instanciação do modelo com velocidade de salto arbitrária
            model = new PlayerModel(10f, mockRigidbody);

            // Reset dos flags dos eventos
            jumpDisparado = false;
            landDisparado = false;

            // Subscrição dos eventos
            model.OnJump += () => jumpDisparado = true;
            model.OnLand += () => landDisparado = true;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(dummyObject);
        }

        [Test]
        public void Jump_DeveDispararEvento_OnJump()
        {
            // Força o estado grounded para true
            model.Land(); // necessário para garantir grounded == true

            // Ação de salto
            model.Jump();

            Assert.IsTrue(jumpDisparado, "O evento OnJump devia ter sido disparado.");
        }

        [Test]
        public void Land_DeveDispararEvento_OnLand()
        {
            // Simula o jogador no ar (grounded == false por defeito)
            model.Land(); // grounded = true
            model.Jump(); // grounded = false

            // Ação de aterrar
            model.Land();

            Assert.IsTrue(landDisparado, "O evento OnLand devia ter sido disparado.");
        }

        [Test]
        public void Jump_NaoDisparaSeNaoEstiverGrounded()
        {
            model.Jump(); // grounded == false por defeito

            Assert.IsFalse(jumpDisparado, "O evento OnJump não devia ter sido disparado sem grounded.");
        }
        
        [Test]
        public void Jump_DeveAlterarGroundedParaFalse()
        {
            // Arrange: simula que o jogador aterrou (está grounded)
            model.Land(); // define Grounded como true internamente

            Assert.IsTrue(model.Grounded, "Grounded devia estar true após aterragem simulada.");

            // Act
            model.Jump();

            // Assert
            Assert.IsFalse(model.Grounded, "Grounded devia estar false após o salto.");
        }

        [Test]
        public void Land_NaoDisparaSeJaEstiverGrounded()
        {
            model.Land(); // grounded = true
            landDisparado = false; // reset

            model.Land(); // tentar aterrar de novo sem ter saltado

            Assert.IsFalse(landDisparado, "O evento OnLand não devia ser disparado se já estiver no chão.");
        }
    }
}