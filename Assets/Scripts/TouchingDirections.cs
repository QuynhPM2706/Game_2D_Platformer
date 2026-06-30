using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchingDirection : MonoBehaviour
{
    // ==========================================
    // PHẦN 1: KHAI BÁO CÁC THÔNG SỐ CÀI ĐẶT
    // ==========================================
    
    // castFilter: Bộ lọc để quyết định xem tia quét (raycast) của mình sẽ va chạm với những Layer nào (ví dụ: chỉ quét trúng Layer "Ground").
    public ContactFilter2D castFilter;
    
    // Khoảng cách quét tia (tia quét dài bao nhiêu mét trong Unity). 
    // Chỉnh các số này trong Inspector để tia quét vừa vặn chạm đất/tường.
    public float groundDistance = 0.05f;
    public float wallDistance = 0.2f;
    public float ceilingDistance = 0.05f;

    // Biến dùng để chứa các component lấy từ nhân vật
    CapsuleCollider2D touchingCol; // Khung va chạm của nhân vật
    Animator animator;             // Bộ điều khiển hoạt ảnh

    // Mảng chứa kết quả trả về khi tia quét đụng trúng vật thể.
    // Khai báo sẵn mảng có 5 phần tử (tối đa chứa được thông tin của 5 vật thể bị đụng trúng cùng lúc).
    RaycastHit2D[] groundHits = new RaycastHit2D[5];
    RaycastHit2D[] wallHits = new RaycastHit2D[5];
    RaycastHit2D[] ceilingHits = new RaycastHit2D[5];

    // ==========================================
    // PHẦN 2: CÁC BIẾN TRẠNG THÁI (PROPERTY)
    // ==========================================

    // --- 1. KIỂM TRA MẶT ĐẤT ---
    [SerializeField]
    private bool _isGrounded = true; // Biến ẩn (private) lưu giá trị thực
    public bool IsGrounded // Biến công khai (Property) để các script khác đọc
    {
        get { return _isGrounded; }
        private set // Chỉ cho phép đổi giá trị từ bên trong file script này
        {
            _isGrounded = value;
            // Mỗi khi giá trị chạm đất thay đổi, lập tức báo cho Animator biết để đổi Animation
            animator.SetBool(AnimationStrings.isGrounded, value);
        }
    }

    // --- 2. KIỂM TRA TƯỜNG ---
    [SerializeField]
    private bool _isOnWall = false;
    public bool IsOnWall
    {
        get { return _isOnWall; }
        private set
        {
            _isOnWall = value;
            animator.SetBool(AnimationStrings.isOnWall, value);
        }
    }

    // --- 3. KIỂM TRA TRẦN NHÀ ---
    [SerializeField]
    private bool _isOnCeiling = false;
    public bool IsOnCeiling
    {
        get { return _isOnCeiling; }
        private set
        {
            _isOnCeiling = value;
            animator.SetBool(AnimationStrings.isOnCeiling, value);
        }
    }

    // Xác định hướng để quét tia tìm tường (Quét bên trái hay bên phải?).
    // Dùng cú pháp (=>) viết tắt. Trả về Vector2.right (phải) nếu nhân vật đang quay mặt sang phải (localScale.x > 0), ngược lại trả về Vector2.left (trái).
    private Vector2 wallCheckDirection => gameObject.transform.localScale.x > 0 ? Vector2.right : Vector2.left;


    // ==========================================
    // PHẦN 3: CÁC HÀM HỆ THỐNG CỦA UNITY
    // ==========================================

    // Awake() được tự động gọi lên NGAY LẬP TỨC khi game vừa chạy, trước cả hàm Start().
    // Hàm này thường dùng để "móc nối" và lấy các component cần thiết.
    private void Awake()
    {
        touchingCol = GetComponent<CapsuleCollider2D>(); // Lấy khung Collider 2D trên người nhân vật
        animator = GetComponent<Animator>();             // Lấy bộ Animator trên người nhân vật
    }

    // FixedUpdate() chạy theo nhịp đập cố định của hệ thống Vật lý (Physics) trong Unity (mặc định 50 lần/giây).
    // Mọi tính toán liên quan đến lực, di chuyển, quét va chạm đều NÊN đặt ở đây để game không bị giật lag.
    void FixedUpdate()
    {
        // Ý nghĩa của hàm Cast: Phát tia quét từ khung Collider (touchingCol).
        // Tham số 1: Hướng quét (Ví dụ: Vector2.down là quét xuống dưới đất)
        // Tham số 2: Bộ lọc (castFilter) - chỉ quét những gì được cho phép
        // Tham số 3: Kết quả cất vào đâu (groundHits)
        // Tham số 4: Tia dài bao nhiêu (groundDistance)
        // Kết quả trả về của hàm Cast là TỔNG SỐ LƯỢNG vật thể mà tia chạm phải. Nếu > 0 nghĩa là CÓ chạm.

        // Cập nhật trạng thái liên tục:
        IsGrounded = touchingCol.Cast(Vector2.down, castFilter, groundHits, groundDistance) > 0;
        IsOnWall = touchingCol.Cast(wallCheckDirection, castFilter, wallHits, wallDistance) > 0;
        IsOnCeiling = touchingCol.Cast(Vector2.up, castFilter, ceilingHits, ceilingDistance) > 0;
    }
}