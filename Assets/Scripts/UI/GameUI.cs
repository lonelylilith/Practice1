using TMPro;
using UnityEngine;

namespace UI
{
    public class GameUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI missText;
        
        private int _score;
        private int _missing;

        public void Plusscore()
        {
            scoreText.text = $"Количество попаданий: {++_score}";
        }

        public void Plusmiss()
        {
            missText.text = $"Промахи: {++_missing}";
        }
    }
}