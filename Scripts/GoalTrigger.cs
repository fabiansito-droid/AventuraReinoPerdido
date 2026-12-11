using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public VictoryManager victoryManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡El jugador llegó a la meta!");

            if (victoryManager != null)
            {
                victoryManager.CompletarNivel();
            }
        }
    }
}