using System;
using UnityEngine;
using UnityEngine.Pool;

namespace YokaiDungeon.Combat
{
    public class OfudaPool : MonoBehaviour
    {
        [Header("Pool Settings")]
        [SerializeField] private OfudaProjectile _prefab;
        [SerializeField] private int _defaultCapacity = 15; // Số lượng dự kiến
        [SerializeField] private int _maxSize = 50; // Tối đa giữ trong khay

        private ObjectPool<OfudaProjectile> _pool;

        private void Awake()
        {
            // Khởi tạo "khay" chứa đạn và chỉ cho Unity biết phải làm gì ở 4 tình huốngn
            _pool = new ObjectPool<OfudaProjectile>(
                createFunc: CreateProjectile,           // 1. Khi khay hết đạn, tạo viên mới như thế nào ?
                actionOnGet: OnTakeFromPool,            // 2. Khi lấy đạn từ khay ra, làm gì ? 
                actionOnRelease: OnReturnToPool,        // 3. Khi trả đạn về khay, làm gì ? 
                actionOnDestroy: OnDestroyPoolObject,   // 4. Khi khay đầy (>50) mà vẫn trả về, huỷ bỏ thế nào ?
                collectionCheck: true,
                defaultCapacity: _defaultCapacity,
                maxSize: _maxSize
                );
        }


        // 1. Tạo mới 1 viên đạn (chỉ chạy khi chay chưa đủ đạn để dùng)
        private OfudaProjectile CreateProjectile()
        {
            OfudaProjectile projectile = Instantiate(_prefab, transform);
            projectile.SetPool(_pool); // Đưa địa chỉ của khay cho viên đạn nhớ để tự trả về
            return projectile;
        }

        // 2. Lấy ra dùng -> Bật GameObject lên
        private void OnTakeFromPool(OfudaProjectile projectile)
        {
            projectile.gameObject.SetActive(true);
        }

        // 3. Trả về khay -> Tắt GameObject đi (nằm chờ lần sau)
        private void OnReturnToPool(OfudaProjectile projectile)
        {
            projectile.gameObject.SetActive(false);
        }

        // 4. Vượt qua _maxSize thì mới Destroy thật
        private void OnDestroyPoolObject(OfudaProjectile projectile)
        {
            Destroy(projectile.gameObject);
        }

        // Hàm public để PlayerRangedAttack gọi khi bắn
        public OfudaProjectile Get(Vector3 position, Quaternion rotation)
        {
            OfudaProjectile projectile = _pool.Get(); // Tự gọi OnTakeFromPool (hoặc CreateProjectile nếu hết)
            projectile.transform.SetPositionAndRotation(position, rotation);
            return projectile;
        }
    }
}
