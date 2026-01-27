using Score.UI;

namespace Score
{
    public class ScoreManager : IScoreManager
    {
        private readonly ScoreUI _scoreUI;
        private int _score = 0;
        public ScoreManager(ScoreUI scoreUI)
        {
            _scoreUI = scoreUI;
            _scoreUI.RedrawScore(_score);
        }
        public void AddScore(int score = 1)
        {
            _score += score;
            _scoreUI.RedrawScore(_score);
        }
    }
}
