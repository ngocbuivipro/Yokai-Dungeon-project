using UnityEngine;
using UnityEngine.InputSystem;
using YokaiDungeon.Combat;

namespace YokaiDungeon.Player
{
    public class PlayerRangedAttack : MonoBehaviour
    {
        [Header("Ranged Settings")]
        [SerializeField] private GameObject _ofudaPrefab;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private PlayerStatsSO _stats;
        [Header("Input")]
        [SerializeField] private InputActionReference _rangedAttackAction;

        private float _cooldownTimer;

        private void OnEnable()
        {
            if (_rangedAttackAction != null) _rangedAttackAction.action.Enable();
        }
        private void OnDisable()
        {
            if (_rangedAttackAction != null) _rangedAttackAction.action.Disable();
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }

            if (_rangedAttackAction != null && _rangedAttackAction.action.WasPressedThisFrame() && _cooldownTimer <= 0f)
            {
                FireOfuda();
            }
        }

        private void FireOfuda()
        {
            if (_ofudaPrefab == null || _firePoint == null || _stats == null) return;
            _cooldownTimer = _stats.RangedCooldown;

            GameObject ofudaObj = Instantiate(_ofudaPrefab, _firePoint.position, _firePoint.rotation);
            if (ofudaObj.TryGetComponent(out OfudaProjectile projectile))
            {
                projectile.Initialize(_stats.ProjectileSpeed, _stats.RangedDamage, _stats.ProjectileLifeTime);            }

        }
    }

}
