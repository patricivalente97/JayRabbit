using NUnit.Framework;
using Sources.Menus.Scripts;
using UnityEngine;

namespace Sources.Tests
{
    
    // Testes dos eventos definidos no GameOverModel (OnGameOver e OnRestart).
    public class TestGameOverEventos
    {
        [Test]
        public void MarcarGameOver_Dispara_OnGameOver()
        {
            // Cria um GameObject temporário e adiciona o GameOverModel
            var go = new GameObject("GameOverObj");
            var model = go.AddComponent<GameOverModel>();

            // Variável para verificar se o evento foi chamado
            bool eventoChamado = false;

            // Subscreve ao evento OnGameOver
            model.OnGameOver += () => eventoChamado = true;

            // Chama o método que deve disparar o evento
            model.MarcarGameOver();

            // Verifica se o evento foi disparado
            Assert.IsTrue(eventoChamado, "O evento OnGameOver não foi disparado após MarcarGameOver().");

            Object.DestroyImmediate(go); // limpa após o teste
        }

        [Test]
        public void MarcarRestart_Dispara_OnRestart()
        {
            // Cria um GameObject temporário e adiciona o GameOverModel
            var go = new GameObject("GameOverObj");
            var model = go.AddComponent<GameOverModel>();

            // Garante que o estado está em GameOver antes de tentar reiniciar
            model.MarcarGameOver();

            // Variável para verificar se o evento foi chamado
            bool eventoChamado = false;

            // Subscreve ao evento OnRestart
            model.OnRestart += () => eventoChamado = true;

            // Chama o método que deve disparar o evento
            model.MarcarRestart();

            // Verifica se o evento foi disparado
            Assert.IsTrue(eventoChamado, "O evento OnRestart não foi disparado após MarcarRestart().");

            Object.DestroyImmediate(go); // limpa após o teste
        }
    }
}