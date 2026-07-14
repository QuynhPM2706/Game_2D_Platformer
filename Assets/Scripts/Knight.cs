using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(TouchingDirection), typeof(Damageable))]
public class Knight : MonoBehaviour
{
    // THAY ĐỔI Ở ĐÂY: Dùng gia tốc và tốc độ tối đa thay cho walkSpeed cũ
    public float walkAcceleration = 50f; // Tốc độ tăng tốc (Bạn có thể tăng giảm trên Inspector)
    public float maxSpeed = 3f; // Tốc độ tối đa khi đi bộ
    public float walkStopRate = 0.05f; // Tốc độ giảm dần khi quái vật dừng lại
    
    public DetectionZone attackZone; 
    public DetectionZone cliffDetectionZone; 

    public enum WalkableDirection { Right, Left }

    [SerializeField]
    private WalkableDirection _walkDirection;
    private Vector2 walkDirectionVector = Vector2.right;
    private Transform target;

    public WalkableDirection WalkDirection
    {
        get { return _walkDirection; }
        set
        {
            if (_walkDirection != value)
            {
                // Lật ngược hình ảnh quái vật khi đổi hướng
                gameObject.transform.localScale = new Vector2(gameObject.transform.localScale.x * -1, gameObject.transform.localScale.y);

                if (value == WalkableDirection.Right)
                {
                    walkDirectionVector = Vector2.right;
                }
                else if (value == WalkableDirection.Left)
                {
                    walkDirectionVector = Vector2.left;
                }
            }

            _walkDirection = value;
        }
    }

    Rigidbody2D rb;
    TouchingDirection touchingDirection; 
    Animator animator;
    Damageable damageable;
    
    public bool _hasTarget = false;
    public bool HasTarget { 
        get { return _hasTarget; } 
        private set { 
            _hasTarget = value; 
            animator.SetBool(AnimationStrings.hasTarget, value); 
        } 
    } 

    public bool CanMove
    {
        get { return animator.GetBool(AnimationStrings.canMove); }
    }

    public float AttackCooldown {
        get { return animator.GetFloat(AnimationStrings.attackCooldown); }
        set { animator.SetFloat(AnimationStrings.attackCooldown, Mathf.Max(value, 0)); } 
    } 
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        touchingDirection = GetComponent<TouchingDirection>();
        animator = GetComponent<Animator>();
        damageable = GetComponent<Damageable>();
    }

    void Update()
    {
        target = FindTarget();
        HasTarget = target != null;
        if(AttackCooldown > 0)
        {
            AttackCooldown -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (!damageable.LockVelocity) 
        {
            if (HasTarget && target != null)
            {
                if (target.position.x > transform.position.x)
                {
                    WalkDirection = WalkableDirection.Right;
                }
                else if (target.position.x < transform.position.x)
                {
                    WalkDirection = WalkableDirection.Left;
                }

                if (CanMove)
                {
                    rb.velocity = new Vector2(
                        Mathf.Clamp(rb.velocity.x + (walkAcceleration * walkDirectionVector.x * Time.fixedDeltaTime), -maxSpeed, maxSpeed),
                        rb.velocity.y);
                }
                else
                {
                    rb.velocity = new Vector2(Mathf.Lerp(rb.velocity.x, 0, walkStopRate), rb.velocity.y);
                }
            }
            else
            {
                if (touchingDirection.IsGrounded && touchingDirection.IsOnWall || cliffDetectionZone.detectedColliders.Count == 0)
                {
                    FlipDirection();
                }

                if(CanMove)
                {
                    rb.velocity = new Vector2(
                        Mathf.Clamp(rb.velocity.x + (walkAcceleration * walkDirectionVector.x * Time.fixedDeltaTime), -maxSpeed, maxSpeed), 
                        rb.velocity.y);
                }
                else 
                {
                    rb.velocity = new Vector2(Mathf.Lerp(rb.velocity.x, 0, walkStopRate), rb.velocity.y);
                }
            }
        }
   }
    
    private void FlipDirection()
    {
        if (WalkDirection == WalkableDirection.Right)
        {
            WalkDirection = WalkableDirection.Left;
        }
        else if (WalkDirection == WalkableDirection.Left)
        {
            WalkDirection = WalkableDirection.Right;
        }
    }

    private Transform FindTarget()
    {
        if (attackZone == null || attackZone.detectedColliders.Count == 0)
        {
            return null;
        }

        foreach (Collider2D collider in attackZone.detectedColliders)
        {
            if (collider != null && collider.CompareTag("Player"))
            {
                return collider.transform;
            }
        }

        return null;
    }

    public void OnHit(int damage, Vector2 knockback)
    {   
        rb.velocity = new Vector2(knockback.x, rb.velocity.y + knockback.y);
    }
}