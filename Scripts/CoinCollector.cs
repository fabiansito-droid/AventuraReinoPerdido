
using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡Moneda recolectada!");

            GameManager.instancia.AgregarMoneda();

            Destroy(gameObject);
        }
    }
}
