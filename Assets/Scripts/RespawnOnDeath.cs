using UnityEngine;

public class RespawnOnDeath : MonoBehaviour
{
    private Damageable damageable;

    [SerializeField]
    private float respawnDelay = 1.5f; // thời gian chờ animation chết


    private void Awake()
    {
        damageable = GetComponent<Damageable>();
    }


    private void OnEnable()
    {
        damageable.damageableDeath.AddListener(OnDeath);
    }


    private void OnDisable()
    {
        damageable.damageableDeath.RemoveListener(OnDeath);
    }


    private void OnDeath()
    {
        Debug.Log("Player died");

        // đợi animation chết chạy xong
        Invoke(nameof(Respawn), respawnDelay);
    }


    private void Respawn()
    {
        // đưa Player về checkpoint
        RespawnManager.instance.RespawnPlayer();


        // hồi máu
        damageable.Health = damageable.MaxHealth;


        // cập nhật thanh HP
        CharacterEvents.characterHealed?.Invoke(
            gameObject,
            damageable.MaxHealth
        );


        // cho Player sống lại
        damageable.IsAlive = true;


        Debug.Log("Player respawned");
    }
}