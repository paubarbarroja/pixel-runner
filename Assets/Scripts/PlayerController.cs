using UnityEngine;

namespace PixelRunner
{
    /// <summary>
    /// Control del jugador: salto (tap / click / barra espaciadora) y detección
    /// de suelo mediante un pequeño OverlapCircle bajo los pies. Requiere
    /// Rigidbody2D (Dynamic) + Collider2D en el mismo GameObject.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Salto")]
        public float jumpForce = 12f;
        public Transform groundCheck;
        public float groundCheckRadius = 0.15f;
        public LayerMask groundLayer;

        [Header("Animación (opcional)")]
        public Animator animator;

        private Rigidbody2D _rb;
        private bool _isGrounded;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            _isGrounded = groundCheck != null &&
                          Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            if (animator != null)
                animator.SetBool("IsGrounded", _isGrounded);

            bool jumpPressed = Input.GetButtonDown("Jump") ||
                                Input.GetKeyDown(KeyCode.Space) ||
                                Input.GetMouseButtonDown(0);

            if (jumpPressed && _isGrounded)
            {
                _rb.velocity = new Vector2(_rb.velocity.x, 0f);
                _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                if (animator != null)
                    animator.SetTrigger("Jump");
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Obstacle"))
            {
                GameManager.Instance?.GameOver();
                if (animator != null)
                    animator.SetTrigger("Die");
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Coin"))
            {
                GameManager.Instance?.AddBonusScore(50f);
                Destroy(other.gameObject);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
