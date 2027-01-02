using UnityEngine;
using UnityEngine.InputSystem;
using YokaiDungeon.Combat;

namespace YokaiDungeon.Player
{
    public class PlayerMeleeAttack : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private PlayerStatsSO _stats;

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
            if (_attackPoint == null || _stats == null) return;
            _cooldownTimer = _stats.MeleeCooldown;

            //Quét tất cả Collider2D thuộc _enenmyLayer trong vòng tròn chém
            Collider2D[] hits = Physics2D.OverlapCircleAll(_attackPoint.position, _stats.MeleeRadius, _enemyLayer);

            foreach (Collider2D hit in hits)
            {
                Debug.Log($"Hit {hit.name}");
                if (hit.TryGetComponent(out IDamageable damageable))
                {
                    Vector2 knockbackDir = (hit.transform.position - transform.position).normalized;
                    damageable.TakeDamage(_stats.MeleeDamage, knockbackDir);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_attackPoint == null || _stats == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_attackPoint.position, _stats.MeleeRadius);
        }

    }

}
