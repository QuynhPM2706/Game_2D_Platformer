using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    public int damage = 10;
    public float damageInterval = 0.5f; // mỗi 0.5 giây gây damage

    private float timer = 0;


    private void OnTriggerStay2D(Collider2D collision)
    {
        Damageable damageable = collision.GetComponent<Damageable>();

        if (damageable != null)
        {
            timer += Time.deltaTime;

            if (timer >= damageInterval)
            {
                damageable.Hit(
     damage,
     new Vector2(0, 5)
 );

                timer = 0;
            }
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        timer = 0;
    }
}