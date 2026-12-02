using System.Collections;
using DefaultNamespace;
using System.Collections.Generic;
using UnityEngine;

    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float jumpForce;
        [SerializeField] private GameObject wings;
        private Rigidbody2D rb;
        private CapsuleCollider2D bodyCollider;
        private readonly HashSet<Collider2D> groundContacts = new();
        private static readonly WaitForFixedUpdate PhysicsStep = new();
        private const float JumpBufferSeconds = 0.1f;
        private float jumpRequestedUntil = float.NegativeInfinity;

        private Animator _animator;

        private Coroutine _flyingRoutine;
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
            bodyCollider = GetComponent<CapsuleCollider2D>();
            _animator = GetComponent<Animator>();
            normalGravity = rb.gravityScale;
        }
        
        internal float HalfWidth => bodyCollider != null
            ? Mathf.Abs(transform.lossyScale.x) * bodyCollider.size.x * 0.5f
            : 0f;

        internal float LandingTime(float rise)
        {
            float gravity = -Physics2D.gravity.y * normalGravity;
            if (rb == null || gravity <= 0f || jumpForce <= 0f)
                return 0f;

            // Semi-implicit Euler advances velocity before position on each physics tick.
            float takeoff = jumpForce / rb.mass - gravity * Time.fixedDeltaTime * 0.5f;
            float discriminant = takeoff * takeoff - 2f * gravity * rise;
            return takeoff > 0f && discriminant >= 0f
                ? (takeoff + Mathf.Sqrt(discriminant)) / gravity
                : 0f;
        }

        public void Tick()
        {
            if (HUDGameMenu.State != HUDGameMenu.RunState.Running ||
                isFlying || groundContacts.Count == 0 || Time.time > jumpRequestedUntil)
                return;

            Jump(jumpForce);
        }

        public void Jump()
        {
            if (HUDGameMenu.State == HUDGameMenu.RunState.Running && !isFlying)
                jumpRequestedUntil = Time.time + JumpBufferSeconds;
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
                float startY = rb.position.y;

                groundContacts.Clear();
                jumpRequestedUntil = float.NegativeInfinity;
                isFlying = true;
                _animator.SetBool(FlyingHash, true);
                if (wings != null)
                    wings.SetActive(true);

                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;

                float targetY = startY + flyingHeight;
                _flyingRoutine = StartCoroutine(MoveToHeight(targetY));
            }
            else
            {
                isFlying = false;
                _animator.SetBool(FlyingHash, false);
                if (wings != null)
                    wings.SetActive(false);
                rb.gravityScale = normalGravity;
                _flyingRoutine = null;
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

                yield return PhysicsStep;
            }

            _flyingRoutine = null;
        }

        private void OnCollisionEnter2D(Collision2D other) => UpdateGroundContact(other);
        private void OnCollisionStay2D(Collision2D other) => UpdateGroundContact(other);

        private void UpdateGroundContact(Collision2D collision)
        {
            if (isFlying || !collision.collider.CompareTag("Ground"))
                return;

            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y > 0.5f && rb.linearVelocity.y <= 0.05f)
                {
                    if (groundContacts.Add(collision.collider))
                        _animator.SetBool(JumpHash, false);
                    return;
                }
            }

            groundContacts.Remove(collision.collider);
        }

        private void OnCollisionExit2D(Collision2D other)
        {
            groundContacts.Remove(other.collider);
        }

        // Apply jump force and trigger the jump animation and sound
        private void Jump(float force)
        {
            jumpRequestedUntil = float.NegativeInfinity;
            groundContacts.Clear();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
            AudioManager.instance?.Play(SoundType.Jump);
            _animator.SetBool(JumpHash, true);
        }
        public void JumpMode(ItemData itemData)
        {
            if (isFlying || HUDGameMenu.State != HUDGameMenu.RunState.Running)
                return;
            Jump(itemData.value);
        }
    }
