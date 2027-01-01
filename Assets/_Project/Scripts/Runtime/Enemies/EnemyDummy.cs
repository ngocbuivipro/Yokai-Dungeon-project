using UnityEngine;
using YokaiDungeon.Combat;

namespace YokaiDungeon.Enemies
{
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyDummy : MonoBehaviour
    {
        [Header("Contact Damage")]
        [SerializeField] private float _contactDamage = 15f;

        private HealthComponent _health;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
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
            if (!collision.gameObject.CompareTag("Player")) return;

            if (collision.gameObject.TryGetComponent(out IDamageable playerDamageable))
            {
                Vector2 knockbackDir = (collision.transform.position - transform.position).normalized;
                playerDamageable.TakeDamage(_contactDamage, knockbackDir);            }
        }
    }

}
