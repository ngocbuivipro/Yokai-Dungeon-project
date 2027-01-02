using UnityEngine;
using UnityEngine.Pool;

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

        // 3 biến mới phục vụ Object Pool
        private IObjectPool<OfudaProjectile> _pool;
        private float _lifeTimer;
        private bool _isReleased;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        // Nhận tham chiếu Pool từ OfudaPool
        public void SetPool(IObjectPool<OfudaProjectile> pool)
        {
            _pool = pool;
        }
        
        // [SỬA] Đưa logic set vận tốc và reset timer vào đây (thay cho Start)
        public void Initialize(float speed, float damage, float lifeTime)
        {
            _speed = speed;
            _damage = damage; 
            _lifeTime = lifeTime;

            _lifeTimer = _lifeTime;
            _isReleased = false;
            _rb.linearVelocity = transform.right * _speed;
        }

        // [THÊM] Tự đếm ngược thời gian sống, hết giờ thì trả về Pool
        private void Update()
        {
            _lifeTimer -= Time.deltaTime;
            if (_lifeTimer <= 0f)
            {
                ReturnToPool();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) return;
            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damage, transform.right);
                ReturnToPool(); // [SỬA] Thay Destroy(gameObject) bằng ReturnToPool()
                return;
            }
            if (!other.isTrigger)
            {
                Debug.Log($"Ofuda hit obstacle: {other.name}");
                ReturnToPool(); // [SỬA] Thay Destroy(gameObject) bằng ReturnToPool()
            }
        }

        // [THÊM] Hàm trả đạn về Pool an toàn (chống gọi trùng 2 lần)
        private void ReturnToPool()
        {
            if (_isReleased) return;
            _isReleased = true;

            _rb.linearVelocity = Vector2.zero;

            if (_pool != null)
            {
                _pool.Release(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

}
