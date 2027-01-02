using UnityEngine;
using UnityEngine.InputSystem;
using YokaiDungeon.Combat;

namespace YokaiDungeon.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private PlayerStatsSO _stats;

        [Header("References")]
        [SerializeField] private Transform _aimPivot;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        [Header("Input")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _dashAction;



        public bool IsInvulnerable => _isDashing; //Property cho phép các script khác kiểm tra xem Player có đang bất tử (i-frame) không

        private Rigidbody2D _rb;
        private HealthComponent _health;
        private Vector2 _moveInput;

        private bool _isDashing;
        private float _dashTimer;
        private float _cooldownTimer;
        private Vector2 _dashDirection;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<HealthComponent>();

            if (_stats != null)
            {
                _health?.Initialize(_stats.MaxHealth);
            } 
        }

        private void OnEnable()
        {
            if (_moveAction != null) _moveAction.action.Enable();
            if (_dashAction != null) _dashAction.action.Enable();

        }

        private void OnDisable()
        {
            if (_moveAction != null) _moveAction.action.Disable();
            if (_dashAction != null) _dashAction.action.Disable();
        }

        private void Update()
        {
            if (_moveAction != null)
            {
                _moveInput = _moveAction.action.ReadValue<Vector2>();
            }

            //Đếm ngược hồi chiêu Dash
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }

            //Kiểm tra đang trong lúc Dash
            if (_isDashing)
            {
                _dashTimer -= Time.deltaTime;
                if (_dashTimer <= 0f)
                {
                    EndDash();
                }
                return;
            }

            //Bắt sự kiện bấm nút Dash
            if (_dashAction != null && _dashAction.action.WasPressedThisFrame() && _cooldownTimer <= 0f)
            {
                StartDash();
            }
        }

        private void StartDash()
        {
            if (_stats == null) return;
            _isDashing = true;
            _health?.SetInvulnerable(true);

            _dashTimer = _stats.DashDuration;
            _cooldownTimer =  _stats.DashCooldown;

            if (_moveInput.sqrMagnitude > 0.01f)
            {
                _dashDirection = _moveInput.normalized;
            }
            else if (_aimPivot != null)
            {
                _dashDirection = _aimPivot.right;
            }
            else
            {
                _dashDirection = Vector2.right;
            }

            SetSpriteAlpha(0.45f); //Làm mở nhân vật để rõ i-frame
        }

        private void EndDash()
        {
            _isDashing = false;
            _health?.SetInvulnerable(false);
            SetSpriteAlpha(1f);
        }

        private void SetSpriteAlpha(float alpha)
        {
            if (_spriteRenderer == null) return;
            Color color = _spriteRenderer.color;
            color.a = alpha;
            _spriteRenderer.color = color;
        }

        private void FixedUpdate()
        {
            if (_stats == null) return;
            if (_isDashing)
            {
                _rb.linearVelocity = _dashDirection * _stats.DashSpeed;
            }
            else
            {
                _rb.linearVelocity = _moveInput.normalized * _stats.MoveSpeed;
            }
        }
    }
}

