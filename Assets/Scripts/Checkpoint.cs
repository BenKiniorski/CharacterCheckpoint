using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Respawn respawn;

    void Awake()
    {
        respawn = GameObject.FindGameObjectWithTag("Spikes").GetComponent<Respawn>();    
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            respawn.respawnPoint = this.gameObject;
        }
    }
}