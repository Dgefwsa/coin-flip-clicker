using Services;

namespace Score
{
    public interface IScoreManager : IService
    {
        public void AddScore(int score = 1);
    }

}
