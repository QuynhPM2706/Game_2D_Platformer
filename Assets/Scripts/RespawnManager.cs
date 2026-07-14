using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager instance;

    public Transform player;

    private Vector3 currentCheckpoint;


    private void Awake()
    {
        instance = this;
    }


    private void Start()
    {
        currentCheckpoint = player.position;
    }


    public void SetCheckpoint(Vector3 position)
    {
        currentCheckpoint = position;
    }


    public void RespawnPlayer()
    {
        player.position = currentCheckpoint;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }
}