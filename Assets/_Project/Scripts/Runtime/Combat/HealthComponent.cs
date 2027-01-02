using System;
using UnityEngine;

namespace YokaiDungeon.Combat
{
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        [Header("Health Settings")]
        [SerializeField] private float _maxHealth = 100f;

        private float _currentHealth;
        private bool _isInvulnerable;

        //Events phát ra khi máu thay đổi (current, max) và khi hết máu
        public event Action<float, float> OnHealthChanged;
        public event Action OnDied;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        public void Initialize(float maxHealth)
        {
            _maxHealth = Mathf.Max(1f, maxHealth);
            _currentHealth = _maxHealth;
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        }

        public void SetInvulnerable(bool invulnerable)
        {
            _isInvulnerable = invulnerable;
        }

        public void TakeDamage(float damage, Vector2 knockbackDirection)
        {
            if (_isInvulnerable || _currentHealth <= 0f) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - damage);

            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
            Debug.Log($"{gameObject.name} took {damage} dmg. HP: {_currentHealth}/{MaxHealth}");

            if (_currentHealth <= 0f)
            {
                OnDied?.Invoke();
            }

        }
    }

}
