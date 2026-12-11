
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡El jugador ha tocado al enemigo!");

            GameManager.instancia.QuitarVida();
        }
    }
}
