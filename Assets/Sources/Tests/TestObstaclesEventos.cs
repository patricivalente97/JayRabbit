using System.Reflection;
using NUnit.Framework;
using Sources.Obstacles.Scripts;
using UnityEngine;
using UnityEngine.TestTools;

namespace Sources.Tests
{
    public class TestObstaclesEventos
    {
        // Objetos usados nos testes
        private GameObject player;
        private GameObject obstacle;
        private GameObject managerObj;
        private GameObject spawnerObj;

        [SetUp]
        public void SetUp()
        {
            // Criar objeto "Player" com colisor
            player = new GameObject("Player");
            player.AddComponent<BoxCollider2D>();

            // Criar obstáculo com colisor (trigger) e controlador
            obstacle = new GameObject("Obstacle");
            obstacle.AddComponent<BoxCollider2D>().isTrigger = true;
            obstacle.AddComponent<CoelhoController>();

            // Criar GameObject para o gestor de obstáculos
            managerObj = new GameObject("ObstacleManager");
            managerObj.AddComponent<ObstacleManager>();

            // Criar GameObject para o spawner
            spawnerObj = new GameObject("ObstacleSpawner");
            spawnerObj.AddComponent<ObstacleSpawner>();
        }

        [TearDown]
        public void TearDown()
        {
            // Destruir todos os objetos após cada teste
            UnityEngine.Object.DestroyImmediate(player);
            UnityEngine.Object.DestroyImmediate(obstacle);
            UnityEngine.Object.DestroyImmediate(managerObj);
            UnityEngine.Object.DestroyImmediate(spawnerObj);
        }

        [Test]
        public void CoelhoController_ExisteNoObstaculo()
        {
            // Verifica se o componente CoelhoController está presente no obstáculo
            var controller = obstacle.GetComponent<CoelhoController>();
            Assert.IsNotNull(controller, "O componente CoelhoController não foi encontrado no obstáculo.");
        }

        [Test]
        public void ObstacleSpawner_DeveLancarErroSemPrefab()
        {
            // Verifica se é lançado erro ao tentar instanciar obstáculo sem prefab definido
            var spawner = spawnerObj.GetComponent<ObstacleSpawner>();
            Assert.IsNotNull(spawner);

            // Obtemos o método público SpawnObstacle por reflexão
            var method = typeof(ObstacleSpawner).GetMethod("SpawnObstacle", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(method, "Método SpawnObstacle não encontrado.");

            // Esperamos que o método lance uma exceção devido à ausência de prefab
            var ex = Assert.Throws<TargetInvocationException>(() => method.Invoke(spawner, null));
            Assert.IsInstanceOf<System.InvalidOperationException>(ex.InnerException);
        }
        
        [Test]
        public void CoelhoModel_DeveRegistarColisaoComPlayer()
        {
            // Arrange
            var go = new GameObject("FakeCoelho");
            var model = go.AddComponent<CoelhoModel>();

            // Verifica o estado inicial
            Assert.IsFalse(model.Perdeu, "Estado inicial deve ser 'Perdeu = false'.");

            // Act
            model.MarcarComoPerdido();

            // Assert
            Assert.IsTrue(model.Perdeu, "Após colisão, o estado 'Perdeu' deve ser true.");

            // Clean-up
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void ObstacleManager_DeveLancarErroSemSpawners()
        {
            // Verifica se o ObstacleManager lança erro ao não ter spawners atribuídos
            var manager = managerObj.GetComponent<ObstacleManager>();
            Assert.IsNotNull(manager);

            // Acedemos ao método privado SpawnRandomObstacle por reflexão
            var method = typeof(ObstacleManager).GetMethod("SpawnRandomObstacle", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(method, "Método SpawnRandomObstacle não encontrado.");

            try
            {
                // Invocamos o método e esperamos que lance exceção
                method.Invoke(manager, null);
            }
            catch (TargetInvocationException ex)
            {
                // Confirmamos que a exceção é do tipo esperado
                LogAssert.Expect(LogType.Error, "[ObstacleManager] Nenhum spawner atribuído na lista.");
                Assert.IsInstanceOf<System.InvalidOperationException>(ex.InnerException);
            }
        }
    }
}