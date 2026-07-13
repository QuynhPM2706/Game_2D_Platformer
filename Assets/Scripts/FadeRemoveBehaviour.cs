using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeRemoveBehaviour : StateMachineBehaviour
{
    public float fadeDelay = 0.0f; // Thời gian chờ trước khi bắt đầu mờ dần
    public float fadeTime = 2f;    // Thời gian để mờ hoàn toàn
    private float timeElapsed = 0f;
    private float fadeDelayElapsed = 0f;
    SpriteRenderer spriteRenderer;
    GameObject objToRemove;
    Color startColor;

    // Hàm này được gọi khi Animator vào State này
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timeElapsed = 0f;
        spriteRenderer = animator.GetComponent<SpriteRenderer>();
        startColor = spriteRenderer.color;
        objToRemove = animator.gameObject;
    }

    // Hàm này được gọi trong mỗi khung hình (frame) khi đang ở State này
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (fadeDelay > fadeDelayElapsed)
        {
            fadeDelayElapsed += Time.deltaTime;
        }
        else
        {
            timeElapsed += Time.deltaTime;

            if (timeElapsed > fadeDelay)
            {
                float newAlpha = startColor.a * (1 - (timeElapsed - fadeDelay) / fadeTime);

                spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);

                if (timeElapsed > fadeDelay + fadeTime)
                {
                    Destroy(objToRemove);
                }
            }
        }

    }
}