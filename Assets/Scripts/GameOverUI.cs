using UnityEngine;
using UnityEngine.UI;

namespace PixelRunner
{
    /// <summary>
    /// Panel de fin de partida: se activa cuando GameManager pasa a
    /// GameOver, muestra puntuación final + récord, y reinicia la escena
    /// al pulsar el botón de reintentar.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        public GameObject panel;
        public Text finalScoreText;
        public Text bestScoreText;
        public Button restartButton;

        private bool _shown;

        private void Awake()
        {
            if (panel != null)
                panel.SetActive(false);

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);
        }

        private void Update()
        {
            if (_shown || GameManager.Instance == null || GameManager.Instance.IsPlaying)
                return;

            Show();
        }

        private void Show()
        {
            _shown = true;
            if (panel != null)
                panel.SetActive(true);

            if (finalScoreText != null)
                finalScoreText.text = $"Puntuación: {GameManager.Instance.Score:0}";

            if (bestScoreText != null)
                bestScoreText.text = $"Récord: {GameManager.Instance.BestScore:0}";
        }

        private void OnRestartClicked()
        {
            GameManager.Instance?.RestartRun();
        }
    }
}
