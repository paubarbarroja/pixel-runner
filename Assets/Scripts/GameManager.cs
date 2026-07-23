using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixelRunner
{
    /// <summary>
    /// Estado global de la partida: velocidad del juego, puntuación y flujo
    /// de inicio / game over / reinicio. Singleton simple accesible desde
    /// cualquier script con GameManager.Instance.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Dificultad")]
        [Tooltip("Velocidad de desplazamiento del mundo al empezar (unidades/seg).")]
        public float startSpeed = 5f;

        [Tooltip("Velocidad máxima que puede alcanzar el juego.")]
        public float maxSpeed = 16f;

        [Tooltip("Cuánto aumenta la velocidad por segundo transcurrido.")]
        public float speedIncreasePerSecond = 0.08f;

        [Header("Puntuación")]
        [Tooltip("Puntos por segundo sobrevivido (además de las monedas).")]
        public float scorePerSecond = 10f;

        public bool IsPlaying { get; private set; }
        public float CurrentSpeed { get; private set; }
        public float Score { get; private set; }
        public float BestScore { get; private set; }

        private const string BestScoreKey = "pixelrunner_best_score";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            BestScore = PlayerPrefs.GetFloat(BestScoreKey, 0f);
        }

        private void Start()
        {
            StartRun();
        }

        private void Update()
        {
            if (!IsPlaying) return;

            CurrentSpeed = Mathf.Min(maxSpeed, CurrentSpeed + speedIncreasePerSecond * Time.deltaTime);
            Score += scorePerSecond * Time.deltaTime;
        }

        public void StartRun()
        {
            IsPlaying = true;
            CurrentSpeed = startSpeed;
            Score = 0f;
            Time.timeScale = 1f;
        }

        public void AddBonusScore(float amount)
        {
            if (!IsPlaying) return;
            Score += amount;
        }

        public void GameOver()
        {
            if (!IsPlaying) return;
            IsPlaying = false;

            if (Score > BestScore)
            {
                BestScore = Score;
                PlayerPrefs.SetFloat(BestScoreKey, BestScore);
                PlayerPrefs.Save();
            }
        }

        public void RestartRun()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
