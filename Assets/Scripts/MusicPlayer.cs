using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioSource introSource;
    public AudioSource loopSource;

    // Biến instance dùng để giữ cho MusicPlayer không bị phá hủy khi chuyển/tải lại Scene
    public static MusicPlayer instance;

    private void Awake()
    {
        // Kiểm tra xem đã có MusicPlayer nào trong màn hình chưa
        if (instance == null)
        {
            instance = this;
            // Giữ cho object này tồn tại qua các Scene
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Nếu đã có một MusicPlayer khác đang chạy, hủy cái mới này đi để nhạc không bị chèn lên nhau
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (introSource != null && loopSource != null)
        {
            // Phát đoạn nhạc dạo đầu ngay lập tức
            introSource.Play();

            // Hẹn giờ cho đoạn nhạc Loop phát ngay tại chính xác mili-giây mà đoạn dạo đầu kết thúc
            loopSource.PlayScheduled(AudioSettings.dspTime + introSource.clip.length);
        }
    }
}