using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healthRestore = 20; // Lượng máu hồi lại
    public Vector3 spinRotationSpeed = new Vector3(0, 180, 0); // Tốc độ xoay của bình máu cho đẹp

    AudioSource pickupSource;

    private void Awake()
    {
        pickupSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Làm cho bình máu xoay tròn liên tục
        transform.eulerAngles += spinRotationSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem vật chạm vào có script Damageable không (chỉ ai có máu mới nhặt được)
        Damageable damageable = collision.GetComponent<Damageable>();

        if (damageable != null && damageable.Health < damageable.MaxHealth)
        {
            // Gọi hàm Heal (chúng ta sẽ thêm vào Damageable ở bước 2)
            bool wasHealed = damageable.Heal(healthRestore);

            if (wasHealed)
            {
                // Phát âm thanh nhặt đồ (nếu có AudioSource)
                if (pickupSource != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSource.clip, gameObject.transform.position, pickupSource.volume);
                }

                // Hủy object bình máu biến mất khỏi màn hình
                Destroy(gameObject);
            }
        }
    }
}