using UnityEngine;

namespace PixelRunner
{
    /// <summary>
    /// Bucle infinito de dos (o más) piezas de suelo/fondo idénticas: cuando
    /// una pieza sale por la izquierda de cámara, se recoloca detrás de la
    /// última, dando la sensación de scroll infinito sin instanciar/destruir.
    /// Colocar en un objeto padre con las piezas como hijos, en orden.
    /// </summary>
    public class GroundScroller : MonoBehaviour
    {
        public Transform[] pieces;
        public float pieceWidth = 10f;
        [Tooltip("Multiplicador sobre la velocidad global (usa <1 en el fondo para efecto parallax).")]
        public float speedMultiplier = 1f;
        public float recycleThresholdX = -10f;

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
                return;
            if (pieces == null || pieces.Length == 0)
                return;

            float speed = GameManager.Instance.CurrentSpeed * speedMultiplier;
            float delta = speed * Time.deltaTime;

            float rightmostX = float.MinValue;
            foreach (var piece in pieces)
            {
                piece.position += Vector3.left * delta;
                if (piece.position.x > rightmostX)
                    rightmostX = piece.position.x;
            }

            foreach (var piece in pieces)
            {
                if (piece.position.x < recycleThresholdX)
                {
                    Vector3 pos = piece.position;
                    pos.x = rightmostX + pieceWidth;
                    piece.position = pos;
                    rightmostX = pos.x;
                }
            }
        }
    }
}
