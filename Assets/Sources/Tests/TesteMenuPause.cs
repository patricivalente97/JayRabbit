using NUnit.Framework;
using Sources.Menus.Scripts;
using UnityEngine;

namespace Sources.Tests
{
    public class TesteMenuPause
    {
        private GameObject painel;           // Representa o painel do menu de pausa
        private GameObject imagemAviso;      // Representa a imagem de aviso de erro
        private PauseView pauseView;         // Instância da classe que gere a interface de pausa

        [SetUp]
        public void SetUp()
        {
            // Criação do painel simulado, inicialmente desativado
            painel = new GameObject("PainelPauseMenu");
            painel.SetActive(false);

            // Criação da imagem de aviso simulada, também desativada
            imagemAviso = new GameObject("ImagemAviso");
            imagemAviso.SetActive(false);

            // Instancia a PauseView com os objetos criados (não é MonoBehaviour)
            pauseView = new PauseView(painel, imagemAviso);
        }

        [TearDown]
        public void TearDown()
        {
            // Destroi os objetos após cada teste para libertar memória e evitar conflitos
            Object.DestroyImmediate(painel);
            Object.DestroyImmediate(imagemAviso);
        }

        [Test]
        public void Painel_DeveComecarDesativado()
        {
            // Verifica se o painel está desativado no início (estado esperado)
            Assert.IsFalse(painel.activeSelf, "O painel devia começar desativado.");
        }

        [Test]
        public void MostrarPausa_DeveAtivarPainel()
        {
            // Chama o método que deve ativar o painel
            pauseView.MostrarPausa();

            // Verifica se o painel foi ativado corretamente
            Assert.IsTrue(painel.activeSelf, "MostrarPausa() não ativou o painel.");
        }

        [Test]
        public void EsconderPausa_DeveDesativarPainelEImagemAviso()
        {
            // Ativa ambos os objetos antes do teste
            painel.SetActive(true);
            imagemAviso.SetActive(true);

            // Chama o método que deve desativar os dois
            pauseView.EsconderPausa();

            // Verifica se ambos estão desativados como esperado
            Assert.IsFalse(painel.activeSelf, "EsconderPausa() não desativou o painel.");
            Assert.IsFalse(imagemAviso.activeSelf, "EsconderPausa() não desativou a imagem de aviso.");
        }

        [Test]
        public void MostrarErro_DeveAtivarImagemAviso()
        {
            // Chama o método que ativa a imagem de aviso
            pauseView.MostrarErro();

            // Verifica se a imagem foi ativada corretamente
            Assert.IsTrue(imagemAviso.activeSelf, "MostrarErro() não ativou a imagem de aviso.");
        }
    }
}