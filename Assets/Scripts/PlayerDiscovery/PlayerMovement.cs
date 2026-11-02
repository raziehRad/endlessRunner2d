using System.Collections;
using DefaultNamespace;
using UnityEngine;

    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float jumpForce;
        [SerializeField] private GameObject wings;
        private Rigidbody2D rb;
        private bool isGround;

        private Animator _animator;
        private PlayerStateMachine _playerStateMachine;
        
        private Coroutine _flyingRoutine;
        private float _originalY;
        private float normalGravity;

        [SerializeField] private float flyingSpeed = 4f;
        private bool isFlying;
        private static readonly int JumpHash =
            Animator.StringToHash("_jump");

        private static readonly int FlyingHash =
            Animator.StringToHash("flying");

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            normalGravity = rb.gravityScale;
            _playerStateMachine = GetComponent<PlayerStateMachine>();
        }
        
        public void Tick()
        {
            if (Input.GetKey(KeyCode.Space))
            {
                Jump();
            }
        }

        public void Jump()
        {
            if (!isGround || isFlying)
                return;
            
            Jump(jumpForce);
        }

        // Enable or disable the player's flying mode
        public void SetFlyingMode( bool enable,int flyingHeight )
        {
            if (_flyingRoutine != null)
            {
                StopCoroutine(_flyingRoutine);
                _flyingRoutine = null;
            }
            if (enable)
            {
                _originalY = rb.position.y;

                isFlying = true;
                _animator.SetBool(FlyingHash, true);
                wings.SetActive(true);

                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;

                float targetY = _originalY + flyingHeight;
                _flyingRoutine = StartCoroutine(MoveToHeight(targetY));
            }
            else
            {
                isFlying = false;
                _animator.SetBool(FlyingHash, false);
                wings.SetActive(false);
                rb.gravityScale = normalGravity;
                _flyingRoutine = null;
               // _flyingRoutine = StartCoroutine(ReturnToGround());
            }
        }
        private IEnumerator MoveToHeight(float targetY)
        {
            while (Mathf.Abs(rb.position.y - targetY) > 0.05f)
            {
                float newY = Mathf.MoveTowards(
                    rb.position.y,
                    targetY,
                    flyingSpeed * Time.fixedDeltaTime
                );

                rb.MovePosition(new Vector2(rb.position.x, newY));

                yield return new WaitForFixedUpdate();
            }

            _flyingRoutine = null;
        }
        private IEnumerator ReturnToGround()
        {
            while (Mathf.Abs(rb.position.y - _originalY) > 0.05f)
            {
                float newY = Mathf.MoveTowards(
                    rb.position.y,
                    _originalY,
                    flyingSpeed * Time.fixedDeltaTime
                );

                rb.MovePosition(new Vector2(rb.position.x, newY));

                yield return new WaitForFixedUpdate();
            }

            rb.gravityScale = normalGravity;
            _flyingRoutine = null;
        }
        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.transform.CompareTag("Ground"))
            {
                isGround = true;
                _animator.SetBool(JumpHash,false);
            }
        }
        private void OnCollisionExit2D(Collision2D other)
        {
            if (other.transform.CompareTag("Ground"))
            {
                isGround = false;
                _playerStateMachine.ChangeState(PlayerState.Ideal);
            }
        }
        // Apply jump force and trigger the jump animation and sound
        private void Jump(float force)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
            AudioManager.instance.Play(SoundType.Jump);
            _animator.SetBool(JumpHash, true);
        }
        public void JumpMode(ItemData itemData)
        {
            if (isFlying) return;
            Jump(itemData.value);
        }
    }
