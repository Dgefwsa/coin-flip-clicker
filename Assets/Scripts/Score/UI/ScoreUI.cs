using System;
using TMPro;
using UnityEngine;

namespace Score.UI
{
    public class ScoreUI : MonoBehaviour
    {
        [SerializeField]private TextMeshProUGUI scoreText;
        public void RedrawScore(int score)
        {
            scoreText.text = score.ToString();
        }
        
    }
}
