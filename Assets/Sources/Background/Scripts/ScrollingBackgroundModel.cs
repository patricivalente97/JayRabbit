using UnityEngine;

namespace Sources.Background.Scripts
{
    // Esta classe é o "Modelo" do padrão MVC (Model-View-Controller).
    // // A sua principal responsabilidade é guardar os dados e fazer os cálculos necessários para o scroll dos fundos.
    // //
    // // O que faz:
    // // - Guarda as velocidades de scroll e a velocidade adicional recebidas do controlador.
    // // - Tem um evento (OnOffsetsCalculated) que avisa quando há novos valores de offset para aplicar.
    // // - Sempre que o controlador pede (UpdateOffsets), calcula os novos offsets para cada fundo, com base no tempo do jogo e nas velocidades.
    // // - Depois de calcular, envia os resultados para quem estiver a ouvir (normalmente a View), usando o evento.
    // //
    // // Porque existe:
    // // - Para separar a lógica de cálculo dos offsets da apresentação visual.
    // // - Para que possas mudar a forma como os offsets são calculados sem mexer na parte visual.
    // // - Para tornar o código mais limpo, organizado e fácil de testar.
    using System;

    public class ScrollingBackgroundModel
    {
        public event Action<float[]> OnOffsetsCalculated;

        private readonly float _additionalScrollSpeed;
        private readonly float[] _scrollSpeeds;

        public ScrollingBackgroundModel(float additionalScrollSpeed, float[] scrollSpeeds)
        {
            this._additionalScrollSpeed = additionalScrollSpeed;
            this._scrollSpeeds = scrollSpeeds;
        }

        public void UpdateOffsets(float time)
        {
            try
            {
                var offsets = new float[_scrollSpeeds.Length];
                for (int i = 0; i < _scrollSpeeds.Length; i++)
                    offsets[i] = time * (_scrollSpeeds[i] + _additionalScrollSpeed);

                OnOffsetsCalculated?.Invoke(offsets);
            }
            catch (Exception e)
            {
                Debug.LogError("Falha ao calcular offsets: " + e.Message);
                throw;
            }
        }
    }
}