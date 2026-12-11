
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalTransition : MonoBehaviour
{
    [Header("Configuracion del portal")]
    public string escenaDestino = "Level2";

    [Header("Mensaje de interaccion")]
    public GameObject mensajeInteraccion;

    private bool jugadorCerca = false;

    private void Start()
    {
        if (mensajeInteraccion != null)
        {
            mensajeInteraccion.SetActive(false);
        }
    }

    private void Update()
    {
        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            Time.timeScale = 1f;

            Debug.Log("Cambiando a " + escenaDestino);

            SceneManager.LoadScene(escenaDestino);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;

            if (mensajeInteraccion != null)
            {
                mensajeInteraccion.SetActive(true);
            }

            Debug.Log("Jugador cerca del portal. Presiona E.");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;

            if (mensajeInteraccion != null)
            {
                mensajeInteraccion.SetActive(false);
            }

            Debug.Log("Jugador salió del portal.");
        }
    }
}
