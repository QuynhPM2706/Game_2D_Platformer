using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events; 

public class Damageable : MonoBehaviour
{ 
    public UnityEvent<int, Vector2> damageableHit;
    
    // THÊM MỚI: Sự kiện phát ra khi nhân vật hết máu
    public UnityEvent damageableDeath; 
    
    // THÊM MỚI: Sự kiện phát ra khi nhân vật được hồi máu (Dùng để update thanh máu UI nếu cần)
    public UnityEvent<int, int> damageableHealed; 

    Animator animator;

    [SerializeField] private int _maxHealth = 100;
    public int MaxHealth { get { return _maxHealth; } set { _maxHealth = value; } }
    
    [SerializeField] private int _health = 100;
    public int Health { 
        get { return _health; } 
        set {
            _health = Mathf.Clamp(value, 0, MaxHealth);

            // Nếu máu tụt xuống 0 hoặc thấp hơn -> Đổi trạng thái thành Chết
            if (_health <= 0) { 
                IsAlive = false; 
            } 
        } 
    }

    [SerializeField] private bool _isAlive = true;
    [SerializeField] private bool isInvincible = false;
    private float timeSinceHit = 0;
    public float invincibilityTime = 0.25f;

    public bool IsAlive {
        get { return _isAlive; }
        set { 
            _isAlive = value; 
            animator.SetBool(AnimationStrings.isAlive, value); 
            Debug.Log("IsAlive set " + value);

            // THÊM MỚI: Nếu trạng thái sống bị đổi thành false, kích hoạt sự kiện chết
            if (!value)
            {
                damageableDeath.Invoke();
            }
        }
    }

    public bool LockVelocity {
        get { return animator.GetBool(AnimationStrings.lockVelocity); }
        set { animator.SetBool(AnimationStrings.lockVelocity, value); }
    }

    void Awake() { 
        animator = GetComponent<Animator>(); 
    }

    public void Update() {
        if (isInvincible) {
            timeSinceHit += Time.deltaTime;
            if(timeSinceHit > invincibilityTime) {
                isInvincible = false;
                timeSinceHit = 0;
                LockVelocity = false;
            }
        }
    }
    
    public bool Hit(int damage, Vector2 knockback)
    {
        if(IsAlive && !isInvincible)
        {
            Health -= damage;
            isInvincible = true;
            timeSinceHit = 0;
            
            animator.SetTrigger(AnimationStrings.hitTrigger);
            LockVelocity = true;
            
            damageableHit?.Invoke(damage, knockback); 
            CharacterEvents.characterDamaged?.Invoke(gameObject, damage);

            return true; 
        }
        return false;
    }

    public void ResetLockVelocity()
    {
        LockVelocity = false;
    }

    public bool Heal(int healthRestore)
    {
        if (IsAlive && Health < MaxHealth)
        {
            int maxHeal = Mathf.Max(MaxHealth - Health, 0);
            int actualHeal = Mathf.Min(maxHeal, healthRestore);
            Health += actualHeal;
            
            CharacterEvents.characterHealed?.Invoke(gameObject, actualHeal);
            
            // Gọi thêm sự kiện hồi máu nội bộ
            damageableHealed?.Invoke(actualHeal, Health); 
            
            return true;
        }
        return false;
    }
    public void ResetDamageable()
    {
        Health = MaxHealth;
        IsAlive = true;

        damageableHealed?.Invoke(
            MaxHealth,
            Health
        );
    }
}