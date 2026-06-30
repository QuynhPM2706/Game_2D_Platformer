using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DetectionZone : MonoBehaviour
{
    // Danh sách chứa các vật thể lọt vào vùng nhận diện
    
    public UnityEvent noCollidersRemain;
    public List<Collider2D> detectedColliders = new List<Collider2D>();
    Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    // Khi có vật thể chạm vào vùng Trigger
    private void OnTriggerEnter2D(Collider2D collider)
    {
        detectedColliders.Add(collider);
    }

    // Khi vật thể thoát ra khỏi vùng Trigger
    private void OnTriggerExit2D(Collider2D collider)
    {
        detectedColliders.Remove(collider);
        if (detectedColliders.Count <= 0)
        {
            noCollidersRemain.Invoke();
        }
    }
}