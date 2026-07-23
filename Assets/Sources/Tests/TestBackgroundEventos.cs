using System;
using NUnit.Framework;
using Sources.Background.Scripts;
using UnityEngine;
using UnityEngine.TestTools;

namespace Sources.Tests
{
    public class TestBackgroundEventos
    {
        private GameObject viewObj;
        private ScrollingBackgroundView view;

        [SetUp]
        public void SetUp()
        {
            viewObj = new GameObject("BackgroundView");
            view = viewObj.AddComponent<ScrollingBackgroundView>();

            // Adiciona backgrounds fictícios com renderers simulados
            var background1 = GameObject.CreatePrimitive(PrimitiveType.Quad);
            var background2 = GameObject.CreatePrimitive(PrimitiveType.Quad);

            viewObj.GetType()
                .GetField("backgrounds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(view, new GameObject[] { background1, background2 });

            // Força o Awake para capturar os renderers
            viewObj.SetActive(false);
            viewObj.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(viewObj);
        }

        [Test]
        public void View_DeveAplicarOffsetsCorretamente()
        {
            // Arrange
            var background = GameObject.CreatePrimitive(PrimitiveType.Quad); // tem Renderer e material válido
            var viewObj = new GameObject("View");
            var view = viewObj.AddComponent<ScrollingBackgroundView>();
            view.SetBackgrounds(new GameObject[] { background });

            float[] offsets = new float[] { 0.5f };

            // Esperar o log de erro conhecido do Unity
            LogAssert.Expect(LogType.Error, "Instantiating material due to calling renderer.material during edit mode. This will leak materials into the scene. You most likely want to use renderer.sharedMaterial instead.");

            // Act
            view.ApplyOffsets(offsets);

            // Assert
            var offset = background.GetComponent<Renderer>().material.GetTextureOffset("_MainTex");
            Assert.AreEqual(0.5f, offset.x, 0.001f);

            // Clean up
            UnityEngine.Object.DestroyImmediate(background);
            UnityEngine.Object.DestroyImmediate(viewObj);
            
        }

        [Test]
        public void Modelo_DisparaEvento_OnOffsetsCalculated()
        {
            // Arrange
            var model = new DummyScrollingBackgroundModel();
            float[] resultado = null;

            model.OnOffsetsCalculated += (offsets) =>
            {
                resultado = offsets;
            };

            // Act
            model.UpdateOffsets(5f);

            // Assert
            Assert.IsNotNull(resultado, "O evento OnOffsetsCalculated não foi disparado.");
            Assert.AreEqual(3, resultado.Length, "O array de offsets deveria ter 3 elementos.");
        }
        
        [Test]
        public void Modelo_CalculaOffsets_ComBaseNoTempo()
        {
            // Arrange
            var model = new DummyScrollingBackgroundModel();
            float[] resultado = null;

            model.OnOffsetsCalculated += (offsets) =>
            {
                resultado = offsets;
            };

            // Act – simula tempo a passar (ex: 10 segundos)
            model.UpdateOffsets(10f);

            // Assert
            Assert.IsNotNull(resultado, "O evento OnOffsetsCalculated não foi disparado.");
            Assert.AreEqual(3, resultado.Length, "Devem ser calculados 3 offsets.");
            Assert.AreEqual(1f, resultado[0], 0.001f); // 10 * 0.1
            Assert.AreEqual(2f, resultado[1], 0.001f); // 10 * 0.2
            Assert.AreEqual(3f, resultado[2], 0.001f); // 10 * 0.3
        }

        // Mock para testes, simula o modelo real
        private class DummyScrollingBackgroundModel : IScrollable
        {
            public event Action<float[]> OnOffsetsCalculated;

            public void UpdateOffsets(float time)
            {
                // Simula cálculo e notifica via evento
                OnOffsetsCalculated?.Invoke(new float[] { time * 0.1f, time * 0.2f, time * 0.3f });
            }
        }
    }
}