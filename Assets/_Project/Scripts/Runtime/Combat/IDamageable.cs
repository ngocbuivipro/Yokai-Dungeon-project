using UnityEngine;

namespace YokaiDungeon.Combat
{
    public interface IDamageable
    {
        void TakeDamage(float damage, Vector2 knockbackDirection);
    }
}
