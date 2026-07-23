using UnityEngine;

namespace PixelRunner
{
    /// <summary>
    /// Mueve el objeto hacia la izquierda a la velocidad actual del juego
    /// (GameManager.CurrentSpeed) y se autodestruye al salir de cámara.
    /// Se coloca en obstáculos, monedas y piezas de suelo/fondo.
    /// </summary>
    public class ObstacleMover : MonoBehaviour
    {
        [Tooltip("Multiplicador sobre la velocidad global (1 = normal, 0.5 = parallax lento).")]
        public float speedMultiplier = 1f;

        [Tooltip("Coordenada X a partir de la cual el objeto se destruye.")]
        public float destroyX = -20f;

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
                return;

            float speed = GameManager.Instance.CurrentSpeed * speedMultiplier;
            transform.position += Vector3.left * speed * Time.deltaTime;

            if (transform.position.x < destroyX)
                Destroy(gameObject);
        }
    }
}
