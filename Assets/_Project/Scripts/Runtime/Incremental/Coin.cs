using Game.Player;
using UnityEngine;

namespace Game.Incremental
{
    /// <summary>
    /// Chaque pièce ramassée pendant un tour augmente le score de ce tour (voir GameConfig).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Coin : MonoBehaviour
    {
        [Tooltip("Partie visuelle (cachée quand la pièce est ramassée).")]
        [SerializeField] GameObject visual;
        [SerializeField] float spinSpeed = 180f;
        [Tooltip("Vitesse à laquelle la pièce vole vers le joueur avec l'aimant.")]
        [SerializeField] float magnetSpeed = 14f;

        Collider _collider;
        Renderer[] _renderers;
        Vector3 _home;
        bool _available;

        public bool Available => _available;

        void Reset() => GetComponent<Collider>().isTrigger = true;

        void Awake()
        {
            _collider = GetComponent<Collider>();
            if (_collider is MeshCollider mesh && !mesh.convex)
                mesh.convex = true;
            _collider.isTrigger = true;
            if (visual == null)
                _renderers = GetComponentsInChildren<Renderer>(true);
            _home = transform.position;
        }

        /// <summary>Remet la pièce à sa place, visible ou non.</summary>
        public void SetAvailable(bool available)
        {
            _available = available;
            transform.position = _home;
            _collider.enabled = available;
            if (visual != null) visual.SetActive(available);
            else
                foreach (var renderer in _renderers)
                    renderer.enabled = available;
        }

        void Update()
        {
            if (!_available) return;
            Transform spinTarget = visual != null ? visual.transform : transform;
            spinTarget.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

            var manager = CoinManager.Instance;
            if (manager == null || manager.Player == null || manager.MagnetRange <= 0f) return;
            Vector3 target = manager.Player.position + Vector3.up * 0.7f;
            if ((target - transform.position).sqrMagnitude <= manager.MagnetRange * manager.MagnetRange)
                transform.position = Vector3.MoveTowards(transform.position, target, magnetSpeed * Time.deltaTime);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!_available || other.GetComponentInParent<PlayerController>() == null) return;
            SetAvailable(false);
            CoinManager.Instance?.Collect(this);
        }
    }
}
