using UnityEngine;

namespace YokaiDungeon.Player
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "YokaiDungeon/Data/Player/Stats")]
    public class PlayerStatsSO : ScriptableObject
    {
        [Header("Health")]
        [SerializeField] private float _maxHealth = 100f;

        [Header("Movement & Dash")]
        [SerializeField] private float _moveSpeed = 6f;
        [SerializeField] private float _dashSpeed = 16f;
        [SerializeField] private float _dashDuration = 0.15f;
        [SerializeField] private float _dashCooldown = 0.6f;

        [Header("Melee Attack (Katana)")]
        [SerializeField] private float _meleeDamage = 25f;
        [SerializeField] private float _meleeRadius = 0.8f;
        [SerializeField] private float _meleeCooldown = 0.35f;

        [Header("Ranged Attack (Ofuda)")]
        [SerializeField] private float _rangedDamage = 15f;
        [SerializeField] private float _rangedCooldown = 0.4f;
        [SerializeField] private float _projectileSpeed = 14f;
        [SerializeField] private float _projectileLifeTime = 3f;

        //Read-only property
        public float MaxHealth => _maxHealth;
        public float MoveSpeed => _moveSpeed;
        public float DashSpeed => _dashSpeed;
        public float DashDuration => _dashDuration;
        public float DashCooldown => _dashCooldown;

        public float MeleeDamage => _meleeDamage;
        public float MeleeRadius => _meleeRadius;
        public float MeleeCooldown => _meleeCooldown;

        public float RangedDamage => _rangedDamage;
        public float RangedCooldown => _rangedCooldown;
        public float ProjectileSpeed => _projectileSpeed;
        public float ProjectileLifeTime => _projectileLifeTime;


    }




}
