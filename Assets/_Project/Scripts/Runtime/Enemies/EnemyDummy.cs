using UnityEngine;
using YokaiDungeon.Combat;

namespace YokaiDungeon.Enemies
{
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyDummy : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private EnemyStatsSO _stats;

        private HealthComponent _health;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            if (_stats != null)
            {
                _health.Initialize(_stats.MaxHealth);
            }
        } 

        private void OnEnable()
        {
            _health.OnDied += HandleDeath;
        }

        private void OnDisable()
        {
            _health.OnDied -= HandleDeath;
        }

        private void HandleDeath()
        {
            Debug.Log($"{gameObject.name} defeated");
            Destroy(gameObject);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            //Chỉ đánh trả nếu đụng trúng Player
            if (_stats == null || !collision.gameObject.CompareTag("Player")) return;

            if (collision.gameObject.TryGetComponent(out IDamageable playerDamageable))
            {
                Vector2 knockbackDir = (collision.transform.position - transform.position).normalized;
                playerDamageable.TakeDamage(_stats.ContactDamage, knockbackDir);            }
        }
    }

}
