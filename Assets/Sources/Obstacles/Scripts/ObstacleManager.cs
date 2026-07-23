using System.Collections.Generic;
using UnityEngine;

namespace Sources.Obstacles.Scripts
{
    public class ObstacleManager : MonoBehaviour
    {
        [Tooltip("Lista de referências aos ObstacleSpawner que podem ser acionados.")]
        public List<ObstacleSpawner> spawners = new List<ObstacleSpawner>();

        [Min(0)] public float spawnInterval = 2f;
        float _timer;

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < spawnInterval) return;

            SpawnRandomObstacle();
            _timer = 0f;
        }

        void SpawnRandomObstacle()
        {
            if (spawners == null || spawners.Count == 0)
            {
                Debug.LogWarning("[ObstacleManager] Nenhum spawner atribuído na lista.");
                return;
            }

            // Escolhe um índice aleatório de 0 até spawners.Count-1
            int idx = Random.Range(0, spawners.Count);
            ObstacleSpawner chosen = spawners[idx];

            if (chosen == null)
            {
                Debug.LogWarning($"[ObstacleManager] Spawner na posição {idx} é nulo.");
                return;
            }

            // Garanta que o ObstacleSpawner esteja habilitado, então force o spawn
            // (caso você tenha desabilitado o componente, habilite durante a chamada e depois desabilite de novo, ou chame diretamente o método público)
            chosen.SpawnObstacle();
            Debug.Log($"[ObstacleManager] Disparado spawn no spawner {chosen.name}");
        }
    }
}