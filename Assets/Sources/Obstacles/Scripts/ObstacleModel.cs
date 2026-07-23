using System;
using UnityEngine;

namespace Sources.Obstacles.Scripts
{
    public class ObstacleModel
    {
        public event Action<ObstacleModel> OnSpawned;
        public event Action<ObstacleModel> OnDestroyed;
        public event Action<string> OnErroObstacle;

        public float MoveSpeed { get; }
        public Vector3 Position { get; private set; }

        // Quando X ficar abaixo disto, disparamos OnDestroyed
        private readonly float _destroyX = -15f;

        public ObstacleModel(float moveSpeed, Vector3 spawnPosition)
        {
            MoveSpeed = moveSpeed;
            Position = spawnPosition;
            // Tentar invocar OnSpawned (caso haja subscribe)
            try
            {
                OnSpawned?.Invoke(this);
            }
            catch (Exception ex)
            {
                RegistarErro(ex);
            }
        }

        // Chamado a cada frame para avançar o obstáculo.
        public void Update(float deltaTime)
        {
            try
            {
                Position += Vector3.left * MoveSpeed * deltaTime;

                if (Position.x < _destroyX)
                    OnDestroyed?.Invoke(this);
            }
            catch (Exception ex)
            {
                RegistarErro(ex);
            }
        }
    
        /// Quando quiseres registar/logar um erro, usas este método.
        /// Ele dá um Debug.LogError e propaga a mensagem via evento.
        public void RegistarErro(Exception ex)
        {
            Debug.LogError($"[ObstacleModel] Erro registado: {ex.Message}");
            OnErroObstacle?.Invoke(ex.Message);
        }
    }
}