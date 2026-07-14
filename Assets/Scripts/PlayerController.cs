using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(TouchingDirection), typeof(Damageable))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float runSpeed = 8f;
    public float airWalkSpeed = 3f;
    public float jumpImpulse = 10f;
    Damageable damageable;
    Vector2 moveInput;
    TouchingDirection touchingDirection;
    Rigidbody2D rb;
    Animator animator;
    bowAttack bowAttackComponent;
   

    // --- MỚI THÊM: Biến kiểm tra xem nhân vật có được phép di chuyển không ---
    public bool CanMove
    {
        get
        {
            return animator.GetBool(AnimationStrings.canMove);
        }
    }

    public bool IsAlive
    {
        get
        {
            return animator.GetBool(AnimationStrings.isAlive);
        }
    }

    public float CurrentMoveSpeed
    {
        get
        {
            // --- CẬP NHẬT: Bọc điều kiện CanMove ra ngoài cùng ---
            if (CanMove)
            {
                if (IsMoving && !touchingDirection.IsOnWall)
                {
                    if (touchingDirection.IsGrounded)
                    {
                        if (IsRunning)
                        {
                            return runSpeed;
                        }
                        else
                        {
                            return moveSpeed;
                        }
                    }
                    else
                    {
                        return airWalkSpeed;
                    }
                }
                else
                {
                    // Idle speed is 0
                    return 0;
                }
            }
            else
            {
                // Nếu không được phép di chuyển (ví dụ đang chém), tốc độ bằng 0
                return 0; 
            }
        }
    }

    [SerializeField]
    private bool _isMoving = false;

    public bool IsMoving
    {
        get
        {
            return _isMoving;
        }
        private set
        {
            _isMoving = value;
            animator.SetBool(AnimationStrings.isMoving, value);
        }
    }

    [SerializeField]
    private bool _isRunning = false;

    public bool IsRunning
    {
        get
        {
            return _isRunning;
        }
        private set
        {
            _isRunning = value;
            animator.SetBool(AnimationStrings.isRunning, value);
        }
    }

    public bool _isFacingRight = true;

    public bool IsFacingRight 
    { 
        get { return _isFacingRight; } 
        private set 
        {
            if (_isFacingRight != value)
            {
                // Flip the local scale
                transform.localScale *= new Vector2(-1, 1);
            }
            _isFacingRight = value;
        } 
    }

    

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        touchingDirection = GetComponent<TouchingDirection>();
        damageable = GetComponent<Damageable>();
        // try to find bowAttack component on player or children
        bowAttackComponent = GetComponent<bowAttack>();
        if (bowAttackComponent == null)
        {
            bowAttackComponent = GetComponentInChildren<bowAttack>(true);
        }
    }

    void Start()
    {
    }

    void Update()
    {
        // Fallback: allow right-click to trigger bow attack even if Input System binding is broken.
        if (IsAlive && CanMove)
        {
            bool rightClick = false;

            // New Input System check
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null)
            {
                if (mouse.rightButton.wasPressedThisFrame)
                {
                    rightClick = true;
                }
            }

            // Legacy Input fallback
            if (UnityEngine.Input.GetMouseButtonDown(1))
            {
                rightClick = true;
            }

            if (rightClick)
            {
                Debug.Log("PlayerController: Right-click detected (fallback)");
                animator.SetTrigger(AnimationStrings.bowAttackTrigger);
                if (bowAttackComponent != null)
                {
                    bowAttackComponent.fireArrow();
                }
                else
                {
                    Debug.LogWarning("PlayerController: bowAttack component not found. Cannot fire arrow.");
                }
            }
        }

    }

    void FixedUpdate()
    {
        if (!damageable.LockVelocity)
        {
            rb.velocity = new Vector2(moveInput.x * CurrentMoveSpeed, rb.velocity.y);
            animator.SetFloat(AnimationStrings.yVelocity, rb.velocity.y);
        }
       
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        if (IsAlive)
        {
             IsMoving = moveInput != Vector2.zero;
             SetFacingDirection(moveInput);
        }
        else
        {
            IsMoving = false;
        }  
    }

    private void SetFacingDirection(Vector2 moveInput)
    {
        if(moveInput.x > 0 && !IsFacingRight)
        {
            IsFacingRight = true;
        }
        else if(moveInput.x < 0 && IsFacingRight)
        {
            IsFacingRight = false;
        }
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsRunning = true;
        }
        else if (context.canceled)
        {
            IsRunning = false;
        }
    }

   public void OnJump(InputAction.CallbackContext context) 
    {
        // Thêm chữ Trigger vào AnimationStrings.jumpTrigger
        if (context.started && touchingDirection.IsGrounded && CanMove)
        {
            animator.SetTrigger(AnimationStrings.jumpTrigger); 
            rb.velocity = new Vector2(rb.velocity.x, jumpImpulse);
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        
        if (context.started)
        {
            animator.SetTrigger(AnimationStrings.attackTrigger);
        }
    }

    public void OnBowAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Debug.Log("PlayerController: OnBowAttack called");
            animator.SetTrigger(AnimationStrings.bowAttackTrigger);
            if (bowAttackComponent != null)
            {
                bowAttackComponent.fireArrow();
            }
            else
            {
                Debug.LogWarning("PlayerController: bowAttack component not found. Ensure bowAttack is attached to player or a child object.");
            }
        }
    }

    public void OnHit(int damage, Vector2 knockback)
    {
        
        rb.velocity = new Vector2(knockback.x, rb.velocity.y + knockback.y);

    }
}