using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayOneShotBehaviour : StateMachineBehaviour
{
    public AudioClip soundToPlay;
    public float volume = 1f;
    
    [Header("Thời điểm phát âm thanh")]
    public bool playOnEnter = true;
    public bool playOnExit = false;
    public bool playAfterDelay = false;
    
    [Header("Cài đặt Delay")]
    public float playDelay = 0.25f; // Thời gian chờ trước khi phát nhạc
    private float timeSinceEntered = 0;
    private bool hasDelayedSoundPlayed = false;

    // Hàm này chạy đúng 1 lần khi Animator bắt đầu chuyển vào trạng thái này
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playOnEnter)
        {
            AudioSource.PlayClipAtPoint(soundToPlay, animator.gameObject.transform.position, volume);
        }

        // Reset lại biến thời gian mỗi lần vào state
        timeSinceEntered = 0f;
        hasDelayedSoundPlayed = false;
    }

    // Hàm này chạy liên tục mỗi khung hình khi Animator đang ở trong trạng thái này
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playAfterDelay && !hasDelayedSoundPlayed)
        {
            timeSinceEntered += Time.deltaTime;
            
            // Nếu thời gian chạy lớn hơn thời gian Delay thiết lập -> Phát nhạc
            if (timeSinceEntered >= playDelay)
            {
                AudioSource.PlayClipAtPoint(soundToPlay, animator.gameObject.transform.position, volume);
                hasDelayedSoundPlayed = true;
            }
        }
    }

    // Hàm này chạy đúng 1 lần khi Animator thoát khỏi trạng thái này
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playOnExit)
        {
            AudioSource.PlayClipAtPoint(soundToPlay, animator.gameObject.transform.position, volume);
        }
    }
}