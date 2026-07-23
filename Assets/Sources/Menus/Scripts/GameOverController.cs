// GameOverController.cs

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sources.Menus.Scripts
{
    /// <summary>
    /// Controller que liga o Model e a View, e trata input de restart.
    /// </summary>
    [RequireComponent(typeof(GameOverModel))]
    [RequireComponent(typeof(GameOverView))]
    public class GameOverController : MonoBehaviour
    {
        private GameOverModel _model;
        private GameOverView  _view;

        void Awake()
        {
            _model = GetComponent<GameOverModel>();
            _view  = GetComponent<GameOverView>();
        }

        void OnEnable()
        {
            // Quando o modelo sinaliza Game Over, mostramos o painel e pausamos o jogo
            _model.OnGameOver += HandleGameOver;
            // Quando o modelo sinaliza Restart, retomamos física/tempo e escondemos o painel
            _model.OnRestart  += HandleRestart;
        }

        void OnDisable()
        {
            _model.OnGameOver -= HandleGameOver;
            _model.OnRestart  -= HandleRestart;
        }

        void Update()
        {
            // Se já estamos em Game Over e o jogador pressiona ENTER, solicitamos restart
            if (_model.IsGameOver && Input.GetKeyDown(KeyCode.Return))
            {
                _model.MarcarRestart();
                // recarrega a cena atual
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        private void HandleGameOver()
        {
            // pausa o jogo
            Time.timeScale = 0f;
        
            MenuState.IsAnyMenuOpen = true;
        
            // Ligar o overlay se estiver desativado
            var bw = GameObject.Find("BWOverlay");
            if (bw != null && !bw.activeSelf)
                bw.SetActive(true);
        
            // mostra o menu
            _view.Show();
        }

        private void HandleRestart()
        {
            // retoma o tempo
            Time.timeScale = 1f;
            MenuState.IsAnyMenuOpen = false;
            // esconde o menu
            _view.Hide();
        }
    }
}