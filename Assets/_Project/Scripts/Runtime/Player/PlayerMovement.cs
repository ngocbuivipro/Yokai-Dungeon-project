using UnityEngine;
using UnityEngine.InputSystem;

namespace YokaiDungeon.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 6f;

        [Header("Input")]
        [SerializeField] private InputActionReference _moveAction;

        private Rigidbody2D _rb;
        private Vector2 _moveInput;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            if (_moveAction != null) 
                _moveAction.action.Enable();
        }

        private void OnDisable()
        {
            if (_moveAction != null)
                _moveAction.action.Disable();
        }

        private void Update()
        {
            if  (_moveAction != null)
            {
                _moveInput = _moveAction.action.ReadValue<Vector2>();
            }
        }

        private void FixedUpdate()
        {
            _rb.linearVelocity = _moveInput.normalized * _moveSpeed;
        }
    }
}

