using UnityEngine;

public class HoopTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bola"))
        {
            Rigidbody rb = other.attachedRigidbody;

            if (rb != null && rb.linearVelocity.y < 0)
            {
                if (GameManager.instance != null)
                {
                    GameManager.instance.AdicionarPontos(2);
                }
            }
        }
    }
}