using System;
using UnityEngine;

namespace Sources.Obstacles.Scripts
{
    public class ObstacleSpawner : MonoBehaviour, IObstacleSpawner
    {
        [Tooltip("Prefab with ObstacleController + ObstacleView attached")]
        public GameObject obstaclePrefab;

        [Tooltip("Reference point (e.g. player or camera)")]
        public Transform player;

        [Min(0)] public float minSpawnOffset = 16f;
        [Min(0)] public float maxSpawnOffset = 18f;
        [Min(0)] public float spawnInterval    = 2f;

        [Tooltip("Fixed Y position for all obstacles")]
        public float obstacleY = -2.73f;

        float _timer;

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < spawnInterval) return;

            try
            {
                SpawnObstacle();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ObstacleSpawner] Erro ao spawnar obstáculo: {ex.Message}");
            }

            _timer = 0f;
        }

        public void SpawnObstacle()
        {
            if (obstaclePrefab == null)
                throw new InvalidOperationException("Prefab de obstáculo não está atribuído em ObstacleSpawner.");
        
            float spawnX = UnityEngine.Random.Range(
                player.position.x + minSpawnOffset,
                player.position.x + maxSpawnOffset);
            Vector3 spawnPos = new Vector3(spawnX, obstacleY, 0f);

            Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
            Debug.Log($"[ObstacleSpawner] Obstáculo spawnado em {spawnPos}");
        }
    }
}