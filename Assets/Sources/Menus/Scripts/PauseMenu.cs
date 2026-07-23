using UnityEngine;

namespace Sources.Menus.Scripts
{
    public class PauseMenu : BaseMenu
    {
        [SerializeField] private GameObject pauseMenuImg; // Ligado no Unity
        [SerializeField] private GameObject imagemAviso;  // Ligado no Unity

        private PauseModel model;
        private PauseView view;


        private void Awake()
        {
            model = new PauseModel();
            view = new PauseView(pauseMenuImg, imagemAviso);

            // Liga eventos
            model.OnPausa += () =>
            {
                ((IMenu)this).Show();
                view.MostrarPausa();
                Time.timeScale = 0f;

                MenuState.IsAnyMenuOpen = true; // Indica que o menu está aberto
            };

            model.OnRetomar += () =>
            {
                ((IMenu)this).Hide();
                view.EsconderPausa();
                Time.timeScale = 1f;

                MenuState.IsAnyMenuOpen = false; // Indica que o menu está fechado
            };

            model.OnErroPausa += () =>
            {
                view.MostrarErro();
            };
        }

        private void Update()
        {
            
            if (!IsActive && !MenuState.IsAnyMenuOpen) // Agora verifica se há outro menu aberto
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    model.Pausar();
                }
                else
                {
                    model.VerificarInputErrado(Input.anyKeyDown && !Input.GetKeyDown(KeyCode.Space));
                }
            }
            else if (IsActive)
            {
                if (Input.GetKeyDown(KeyCode.Return))
                {
                    model.Retomar();
                }
            }
        }


    }
}
