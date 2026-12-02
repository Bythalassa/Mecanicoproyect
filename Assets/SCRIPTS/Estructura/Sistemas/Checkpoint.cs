using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SistemaCheckpoint sistema = other.GetComponent<SistemaCheckpoint>();

            if (sistema != null)
            {
                sistema.GuardarCheckpoint(transform.position);
            }
        }
    }
}