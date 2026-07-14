using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable = collision.GetComponent<Damageable>();

        if (damageable != null)
        {
            damageable.Hit(damageable.MaxHealth, Vector2.zero);

            RespawnManager.instance.RespawnPlayer();
        }
    }
}