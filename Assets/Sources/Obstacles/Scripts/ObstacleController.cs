using System;
using UnityEngine;

namespace Sources.Obstacles.Scripts
{
    /// Faz a ligação entre Modelo e View: cria o modelo, atualiza-o a cada frame
    /// e reage aos eventos de spawn e destruição.
    [RequireComponent(typeof(ObstacleView))]
    public class ObstacleController : MonoBehaviour
    {
        [Tooltip("Velocidade com que este obstáculo se move para a esquerda.")]
        public float moveSpeed = 2.9f;
        Rigidbody2D _rb;

        private ObstacleModel _model;
        private ObstacleView  _view;

        void Awake()
        {
            // Obter referência ao componente View e ao Rigidbody2D
            _view = GetComponent<ObstacleView>();
            _rb = GetComponent<Rigidbody2D>();
        }

        void Start()
        {
            try
            {
                // Inicializar o modelo com a posição inicial deste GameObject
                _model = new ObstacleModel(moveSpeed, transform.position);

                // Subscrever aos eventos de "spawn" e "destroy" do modelo
                _model.OnDestroyed   += HandleDestroyed;

                // NOVO: Subscrever ao evento de erro
                _model.OnErroObstacle += _view.MostrarErro;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ObstacleController] Erro ao iniciar modelo: {ex.Message}");
                _view.MostrarErro(ex.Message);
            }
        }

        void Update()
        {
            if (_model == null) return;

            try
            {
                // Atualizar a lógica do modelo 
                _model.Update(Time.deltaTime);

                // Notificar a View para refletir a nova posição
                _view.UpdatePosition(_model.Position);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ObstacleController] Erro na atualização: {ex.Message}");
                _view.MostrarErro(ex.Message);
            }
        }



        private void HandleDestroyed(ObstacleModel m)
        {
            try
            {
                Destroy(gameObject);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ObstacleController] Erro ao destruir GameObject: {ex.Message}");
                _view.MostrarErro(ex.Message);
            }
        }

        void OnDestroy()
        {
            if (_model != null)
            {
                _model.OnDestroyed -= HandleDestroyed;
                _model.OnErroObstacle -= _view.MostrarErro;
            }
        }
    }
}