
using UnityEngine;

public class HoopTrigger : MonoBehaviour
{
    private int pontos = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bola"))
        {
            Rigidbody rb = other.attachedRigidbody;

            if (rb != null && rb.linearVelocity.y < 0)
            {
                pontos += 2;
                Debug.Log("CESTA! Pontuação: " + pontos);
            }
        }
    }
}
