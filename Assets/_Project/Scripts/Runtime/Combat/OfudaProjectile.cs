using UnityEngine;

namespace YokaiDungeon.Combat
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class OfudaProjectile : MonoBehaviour
    {
        [Header("Projectiles Settings")]
        [SerializeField] private float _speed = 14f;
        [SerializeField] private float _damage = 15f;
        [SerializeField] private float _lifeTime = 3f;

        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void Initialize(float speed, float damage, float lifeTime)
        {
            _speed = speed;
            _damage = damage; 
            _lifeTime = lifeTime;
        }

        private void Start()
        {
            _rb.linearVelocity = transform.right * _speed;
            Destroy(gameObject, _lifeTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) return;
            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damage, transform.right);
                Destroy(gameObject);
                return;
            }
            if (!other.isTrigger)
            {
                Debug.Log($"Ofuda hit obstacle: {other.name}");
                Destroy(gameObject);
            }
        }
    }

}
