// `Assets/Sources/Background/Scripts/ScrollingBackgroundController.cs`

using System;

namespace Sources.Background.Scripts
{
    using UnityEngine;

    // Esta classe é o "Controlador" do padrão MVC (Model-View-Controller).
    // A sua principal responsabilidade é fazer a ligação entre os dados (modelo) e a apresentação (vista).
    // 
    // O que faz:
    // - Recebe do Inspector do Unity as definições dos fundos (backgrounds) e as velocidades de scroll.
    // - No início (Awake), garante que a View está atribuída e passa-lhe os backgrounds a usar.
    // - Cria o modelo (ScrollingBackgroundModel) com as velocidades e subscreve o evento que avisa quando há novos offsets para aplicar.
    // - Em cada FixedUpdate, pede ao modelo para calcular os novos offsets, de acordo com o tempo do jogo.
    // - Quando o modelo calcula os offsets, chama a função da View para atualizar a posição das texturas dos fundos.
    // - No fim (OnDestroy), remove a subscrição do evento para evitar problemas de memória.
    //
    // Porque existe:
    // - Para separar a lógica de cálculo (modelo) da lógica de apresentação (vista).
    // - Para permitir que o código seja mais organizado, fácil de manter e de testar.
    // - Para que possas alterar a forma como os fundos são apresentados ou calculados sem mexer em tudo ao mesmo tempo.
    public class ScrollingBackgroundController : MonoBehaviour, IScrollable
    {
        [SerializeField] private float additionalScrollSpeed;
        [SerializeField] private float[] scrollSpeeds;
        [SerializeField] private GameObject[] backgrounds; // 1) Drag your backgrounds here
        [SerializeField] private ScrollingBackgroundView view; // 2) Drag your View here

        private ScrollingBackgroundModel model;

        private void Awake()
        {
            try
            {
                if (view == null)
                    view = GetComponent<ScrollingBackgroundView>(); // fallback if you forgot

                view.SetBackgrounds(backgrounds); // 3) Pass definitions to the View
            }
            catch (NullReferenceException e)
            {
                Debug.LogError("ScrollingBackgroundView não encontrada. Erro: " + e);
                throw;
            }

            model = new ScrollingBackgroundModel(additionalScrollSpeed, scrollSpeeds);
            model.OnOffsetsCalculated += view.ApplyOffsets;
        }

        private void FixedUpdate()
        {
            UpdateOffsets(Time.time);
        }

        private void OnDestroy()
        {
            model.OnOffsetsCalculated -= view.ApplyOffsets;
        }

        public event Action<float[]> OnOffsetsCalculated;
        public void UpdateOffsets(float time)
        {
            model.UpdateOffsets(time);
        }
    }
}