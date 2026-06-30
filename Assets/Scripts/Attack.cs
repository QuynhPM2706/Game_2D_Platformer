using UnityEngine;

public class Attack : MonoBehaviour
{ 
    public int attackDamage = 10;
    public Vector2 knockback = Vector2.zero; // Không có dấu ()

    private void OnTriggerEnter2D(Collider2D collider)
    {
        Damageable damageable = collider.GetComponent<Damageable>();

        if(damageable != null)
        { 

            Vector2 deliverKnockback = transform.parent.localScale.x > 0 ? knockback : new Vector2(knockback.x, knockback.y); // Nếu nhân vật đang quay mặt sang trái, đảo ngược knockback.x
            // Truyền cả damage và knockback vào đây
            bool gotHit = damageable.Hit(attackDamage, deliverKnockback);
            
            if(gotHit) {
                Debug.Log(collider.name + " hit for " + attackDamage);
            }
        }
    }
}