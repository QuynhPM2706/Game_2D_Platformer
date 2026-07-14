using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingEye : MonoBehaviour
{
    public float FlightSpeed = 2f;
    public float waypointReachedDistance = 0.1f;
    public DetectionZone biteDetectionZone;
    public Collider2D deathCollider;
    public List<Transform> waypoints;
    
    Animator animator;
    Rigidbody2D rb;
    Damageable damageable;

    // Điểm tuần tra tiếp theo của FlyingEye
    Transform nextWaypoint;
    // Mục tiêu hiện tại mà FlyingEye đang theo dõi (thường là người chơi)
    Transform target;
    // Chỉ số waypoint đang được dùng trong hành trình tuần tra
    int waypointNum = 0;

    public bool _hasTarget = false;
    public bool HasTarget
    {
        get { return _hasTarget; }
        private set
        {
            _hasTarget = value;
            animator.SetBool(AnimationStrings.hasTarget, value);
        }
    }
    public bool CanMove
    {
        get { return animator.GetBool(AnimationStrings.canMove); }
    }
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        damageable = GetComponent<Damageable>();
    }

    private void Start()
    {
        nextWaypoint = waypoints[waypointNum];
    }
    private void OnEnable()
    {
        damageable.damageableDeath.AddListener(OnDeath);
    }

    // Mỗi frame kiểm tra xem có người chơi nào nằm trong vùng phát hiện không
    void Update()
    {
        target = FindTarget();
        HasTarget = target != null;
    }
    private void FixedUpdate()
    {
        if (damageable.IsAlive)
        {
            if (CanMove)
            {
                Flight();
            }
            else
            {
                rb.velocity = Vector3.zero;
            }
        }
    }
    private void Flight()
    {
        // Nếu đang có mục tiêu và mục tiêu vẫn hợp lệ thì bay theo người chơi
        if (HasTarget && target != null)
        {
            Vector2 directionToTarget = (target.position - transform.position).normalized;
            rb.velocity = directionToTarget * FlightSpeed;
            UpdateDirection();
            return;
        }

        // Nếu không có mục tiêu, quay lại tuần tra theo waypoint
        Vector2 directionToWaypoint = (nextWaypoint.position - transform.position).normalized;

        // Kiểm tra xem FlyingEye đã đến waypoint hiện tại chưa
        float distance = Vector2.Distance(nextWaypoint.position, transform.position);

        rb.velocity = directionToWaypoint * FlightSpeed;
        UpdateDirection();

        // Nếu đã đến waypoint, chuyển sang waypoint tiếp theo
        if (distance <= waypointReachedDistance)
        {
            waypointNum++;

            if (waypointNum >= waypoints.Count)
            {
                // Quay lại waypoint đầu tiên để lặp lại vòng tuần tra
                waypointNum = 0;
            }
            nextWaypoint = waypoints[waypointNum];
        }
    }

    // Tìm mục tiêu trong vùng phát hiện, ưu tiên là người chơi
    private Transform FindTarget()
    {
        if (biteDetectionZone == null || biteDetectionZone.detectedColliders.Count == 0)
        {
            return null;
        }

        foreach (Collider2D collider in biteDetectionZone.detectedColliders)
        {
            if (collider != null && collider.CompareTag("Player"))
            {
                return collider.transform;
            }
        }

        return null;
    }

    private void UpdateDirection()
    {
        Vector3 locScale = transform.localScale;

        // Nếu đang hướng sang phải mà vận tốc sang trái thì lật lại
        if (transform.localScale.x > 0)
        {
            if (rb.velocity.x < 0)
            {
                transform.localScale = new Vector3(-1 * locScale.x, locScale.y, locScale.z);
            }
        }
        else
        {
            // Nếu đang hướng sang trái mà vận tốc sang phải thì lật lại
            if (rb.velocity.x > 0)
            {
                transform.localScale = new Vector3(-1 * locScale.x, locScale.y, locScale.z);
            }
        }
    }
    public void OnDeath()
    {
        // Khi chết, FlyingEye rơi xuống đất thay vì bay tiếp
        rb.gravityScale = 2f;
        rb.velocity = new Vector2(0, rb.velocity.y);
        deathCollider.enabled = true;
    }
}
