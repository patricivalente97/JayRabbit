using System;

namespace Sources.Menus.Scripts
{
    public class PauseModel
    {
        public event Action OnPausa;
        public event Action OnRetomar;
        public event Action OnErroPausa;

        private int inputErradoCount = 0;
        private const int limiteErros = 5;
        private bool isPaused = false;

        public void VerificarInputErrado(bool erro)
        {
            if (erro)
            {
                inputErradoCount++;
                if (inputErradoCount >= limiteErros)
                {
                    inputErradoCount = 0;
                    isPaused = true;
                    OnPausa?.Invoke();
                    OnErroPausa?.Invoke();
                }
            }
        }

        public void Pausar()
        {
            if (!isPaused)
            {
                isPaused = true;
                OnPausa?.Invoke();
            }
        }

        public void Retomar()
        {
            if (isPaused)
            {
                isPaused = false;
                OnRetomar?.Invoke();
            }
        }
    }
}
