using System;
using UnityEngine;

namespace Sources.Menus.Scripts
{
    public class ScoreModel
    {
        private float score = 0f;
        private float timeElapsed = 0f;

        public event Action<int> OnScoreChanged;

        public void UpdateScore(float deltaTime)
        {
            timeElapsed += deltaTime;
            score += 10f * deltaTime; // 10 pontos por segundo

            if (Mathf.FloorToInt(score) != Mathf.FloorToInt(score - 10f * deltaTime))
            {
                OnScoreChanged?.Invoke(Mathf.FloorToInt(score));

                if (Mathf.FloorToInt(score) % 10 == 0 &&
                    Mathf.FloorToInt(score - 10f * deltaTime) < Mathf.FloorToInt(score))
                {
                    score += 5; // bónus de 5 pontos a cada 10s
                }
            }
        }
    }
}