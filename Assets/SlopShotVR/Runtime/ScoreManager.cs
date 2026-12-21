using UnityEngine;

namespace SlopShotVR
{
    /// <summary>
    /// Tracks the player's score and hit statistics for the current session.
    /// Milestone 2: in-memory only. Persistent high scores arrive in Milestone 3.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        public int Score { get; private set; }
        public int ShotsFired { get; private set; }
        public int Hits { get; private set; }

        public float Accuracy => ShotsFired > 0 ? (float)Hits / ShotsFired : 0f;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddScore(int points)
        {
            Score += points;
        }

        public void RegisterShot()
        {
            ShotsFired++;
        }

        public void RegisterHit()
        {
            Hits++;
        }

        public void ResetScore()
        {
            Score = 0;
            ShotsFired = 0;
            Hits = 0;
        }
    }
}
