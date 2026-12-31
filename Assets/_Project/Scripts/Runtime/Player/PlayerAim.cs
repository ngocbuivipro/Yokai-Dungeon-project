using UnityEngine;
using UnityEngine.InputSystem;

namespace YokaiDungeon.Player 
{
    public class PlayerAim : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _aimPivot;

        private Camera _mainCamera;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        private void Update()
        {
            if (_mainCamera == null || _aimPivot == null || Mouse.current == null) return;
            // Đổi toạ độ chuột từ Screen Space sang Game Space
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            Vector2 mouseWorldPos = _mainCamera.ScreenToWorldPoint(mouseScreenPos);

            //Tính góc hướng về chuột và xoay AimPivot
            Vector2 direction = mouseWorldPos - (Vector2)_aimPivot.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            _aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
