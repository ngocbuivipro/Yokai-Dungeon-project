using UnityEngine;
using UnityEngine.InputSystem;
using YokaiDungeon.Combat;

namespace YokaiDungeon.Player
{
    public class PlayerMeleeAttack : MonoBehaviour
    {
        [Header("Attack Settings")]
        [SerializeField] private float _damage = 25f;
        [SerializeField] private float _attackRadius = 0.8f;
        [SerializeField] private float _attackCooldown = 0.35f;
        [SerializeField] private LayerMask _enemyLayer;

        [Header("References")]
        [SerializeField] private Transform _attackPoint;

        [Header("Input")]
        [SerializeField] private InputActionReference _attackAction;


        private float _cooldownTimer;

        private void OnEnable()
        {
            if (_attackAction != null) _attackAction.action.Enable();
        }

        private void OnDisable()
        {
            if (_attackAction != null) _attackAction.action.Disable();
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }

            if (_attackAction != null && _attackAction.action.WasPressedThisFrame() && _cooldownTimer <= 0f)
            {
                PerformAttack();
            }
        }

        private void PerformAttack()
        {
            if (_attackPoint == null) return;
            _cooldownTimer = _attackCooldown;

            //Quét tất cả Collider2D thuộc _enenmyLayer trong vòng tròn chém
            Collider2D[] hits = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRadius, _enemyLayer);

            foreach (Collider2D hit in hits)
            {
                Debug.Log($"Hit {hit.name}");
                if (hit.TryGetComponent(out IDamageable damageable))
                {
                    Vector2 knockbackDir = (hit.transform.position - transform.position).normalized;
                    damageable.TakeDamage(_damage, knockbackDir);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_attackPoint == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_attackPoint.position, _attackRadius);
        }

    }

}
