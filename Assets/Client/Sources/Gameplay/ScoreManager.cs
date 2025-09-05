using Client.Services.Leaderboards;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Client.Gameplay
{
    /// <summary>
    /// This is a placeholder gameplay class to interact with highest score and demo the leaderboard service update.
    /// </summary>
    public class ScoreManager
    {
        private const string Key = "HighestScore";

        private readonly LeaderboardService _leaderboardsService;

        public ScoreManager(LeaderboardService leaderboardsService)
        {
            _leaderboardsService = leaderboardsService;
            _leaderboardsService.UpdateGlobalLeaderboardScore(GetHighestScore());

            PushScoreUpdate();
        }
        
        int GetHighestScore()
        {
            return PlayerPrefs.GetInt(Key);
        }

        void SetHighestScore(int score)
        {
            PlayerPrefs.SetInt(Key, score);
            PlayerPrefs.Save();

            PushScoreUpdate();
        }
        
        public void SetScore(int score)
        {
            var highestScore = GetHighestScore();
            if (score > highestScore)
            {
                SetHighestScore(score);
            }
        }

        private void PushScoreUpdate()
        {
            _leaderboardsService.UpdateGlobalLeaderboardScore(GetHighestScore()).Forget();
        }
    }
}