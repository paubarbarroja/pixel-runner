using UnityEngine;
using UnityEngine.UI;

namespace PixelRunner
{
    /// <summary>
    /// Muestra la puntuación actual en un Text (uGUI) mientras se juega.
    /// </summary>
    public class ScoreUI : MonoBehaviour
    {
        public Text scoreText;
        public string format = "{0:0}";

        private void Update()
        {
            if (GameManager.Instance == null || scoreText == null)
                return;

            scoreText.text = string.Format(format, GameManager.Instance.Score);
        }
    }
}
