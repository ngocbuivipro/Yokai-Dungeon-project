using UnityEngine;

namespace YokaiDungeon.Enemies
{
    [CreateAssetMenu(fileName = "EnemyStats", menuName = "YokaiDungeon/Data/Enemy Stats")]
    public class EnemyStatsSO : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _enemyName = "Yokai";

        [Header("Combat Stats")]
        [SerializeField] private float _maxHealth = 50f;
        [SerializeField] private float _moveSpeed = 3f;
        [SerializeField] private float _contactDamage = 15f;

        public string EnemyName => _enemyName;
        public float MaxHealth => _maxHealth;
        public float MoveSpeed => _moveSpeed;
        public float ContactDamage => _contactDamage;
    }
}
