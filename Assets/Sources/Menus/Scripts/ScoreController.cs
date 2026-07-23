using UnityEngine;

namespace Sources.Menus.Scripts
{
    public class ScoreController : MonoBehaviour
    {
        private ScoreModel model;
        [SerializeField] private ScoreView view;

        private void Awake()
        {
            model = new ScoreModel();
            model.OnScoreChanged += view.UpdateScoreText;
        }

        private void Update()
        {
            model.UpdateScore(Time.deltaTime);
        }
    }
}