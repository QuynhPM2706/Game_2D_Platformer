using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // THÊM DÒNG NÀY ĐỂ UNITY HIỂU TEXTMESHPRO LÀ GÌ

public class HealthText : MonoBehaviour
{
    public Vector3 moveSpeed =  new Vector3(0, 90, 0); // Tốc độ di chuyển của text

    public float timeToFade = 1f;
    RectTransform textTransform;
    
    private float timeElapsed = 0f;
    private Color startColor;
    TextMeshProUGUI textMeshPro;

    void Awake()
    {
        textTransform = GetComponent<RectTransform>();
        // SỬA LỖI: Chữ T đầu tiên phải viết hoa (TextMeshProUGUI)
        textMeshPro = GetComponent<TextMeshProUGUI>(); 
        startColor = textMeshPro.color;
    }

    void Update()
    {
        textTransform.position += moveSpeed * Time.deltaTime;

        // SỬA LỖI: Chữ D phải viết hoa (Time.deltaTime thay vì Time.deltatime)
        timeElapsed += Time.deltaTime; 

        if(timeElapsed < timeToFade)
        {
            float fadeAlpha = startColor.a * (1 - (timeElapsed / timeToFade)); // Ở part 18 Chris dùng dấu chia (/) chỗ này để tính tỷ lệ mờ dần nhé

            // SỬA LỖI: Chữ C phải viết hoa (new Color thay vì new color)
            textMeshPro.color = new Color(startColor.r, startColor.g, startColor.b, fadeAlpha); 
        }
        else
        {
            Destroy(gameObject);
        }
    }
}