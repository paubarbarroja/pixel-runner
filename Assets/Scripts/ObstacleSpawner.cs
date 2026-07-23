using UnityEngine;

namespace PixelRunner
{
    /// <summary>
    /// Genera obstáculos (y opcionalmente monedas) a intervalos aleatorios
    /// fuera de cámara, por la derecha. El intervalo se reduce a medida que
    /// aumenta la velocidad del juego, para mantener la dificultad.
    /// </summary>
    public class ObstacleSpawner : MonoBehaviour
    {
        [Header("Prefabs")]
        public GameObject[] obstaclePrefabs;
        public GameObject[] coinPrefabs;

        [Header("Spawn")]
        public Transform spawnPoint;
        [Range(0f, 1f)] public float coinChance = 0.25f;

        [Header("Ritmo")]
        public float minInterval = 0.7f;
        public float maxInterval = 1.6f;
        [Tooltip("A partir de esta velocidad, el intervalo entre obstáculos es el mínimo.")]
        public float speedForMinInterval = 14f;

        private float _timer;
        private float _nextInterval;

        private void Start()
        {
            ScheduleNext();
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
                return;

            _timer += Time.deltaTime;
            if (_timer >= _nextInterval)
            {
                _timer = 0f;
                Spawn();
                ScheduleNext();
            }
        }

        private void ScheduleNext()
        {
            float speed = GameManager.Instance != null ? GameManager.Instance.CurrentSpeed : 0f;
            float t = Mathf.Clamp01(speed / Mathf.Max(0.01f, speedForMinInterval));
            float baseInterval = Mathf.Lerp(maxInterval, minInterval, t);
            _nextInterval = baseInterval * Random.Range(0.85f, 1.15f);
        }

        private void Spawn()
        {
            if (obstaclePrefabs == null || obstaclePrefabs.Length == 0 || spawnPoint == null)
                return;

            bool spawnCoin = coinPrefabs != null && coinPrefabs.Length > 0 && Random.value < coinChance;
            GameObject prefab = spawnCoin
                ? coinPrefabs[Random.Range(0, coinPrefabs.Length)]
                : obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

            Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        }
    }
}
