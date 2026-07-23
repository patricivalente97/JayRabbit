using TMPro;
using UnityEngine;

namespace Sources.Menus.Scripts
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;

        public void UpdateScoreText(int score)
        {
            try
            {
                scoreText.text = "Score: " + score;
            }
            catch (System.Exception e)
            {
                Debug.LogError("Erro ao atualizar o score: " + e.Message);
            }
        }
    }
}