// CoelhoController.cs

using System.Collections;
using Sources.Menus.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sources.Obstacles.Scripts
{
    /// <summary>
    /// Controller que une Model, View e inicia o fluxo de Game Over.
    /// </summary>
    [RequireComponent(typeof(CoelhoModel), typeof(CoelhoView))]
    public class CoelhoController : MonoBehaviour
    {
    
        CoelhoModel   _model;
        CoelhoView    _view;
        GameOverModel _gameOverModel;

        void Awake()
        {
            _model         = GetComponent<CoelhoModel>();
            _view          = GetComponent<CoelhoView>();
            _gameOverModel = Object.FindFirstObjectByType<GameOverModel>();
            if (_gameOverModel == null)
                Debug.LogWarning("GameOverModel não encontrado na cena!");
        }

        void Update()
        {
            // Se já perdeu e pressiona ENTER, reinicia a cena
            if (_model.Perdeu && Input.GetKeyDown(KeyCode.Return))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        void OnCollisionEnter2D(Collision2D other)
        {
            if (!_model.Perdeu && other.collider.CompareTag("Obstaculo"))
            {
                // 1) Marca o modelo como perdido
                _model.MarcarComoPerdido();

                // 2) Faz recuo + piscagem
                _view.Recuar();
                StartCoroutine(HandleGameOverSequence());
            }
        }

        IEnumerator HandleGameOverSequence()
        {
            // Aguarda o efeito de piscagem
            yield return StartCoroutine(_view.Piscar());
        
            Object.FindFirstObjectByType<GameOverModel>()?.MarcarGameOver();
        
            //Dispara o Game Over (pausa + menu) via GameOverModel
            if (_gameOverModel != null)
                _gameOverModel.MarcarGameOver();
        }
    
    
    }
}