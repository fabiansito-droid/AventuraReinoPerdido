
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [Header("Sistema de monedas")]
    public int monedas = 0;
    public TMP_Text textoMonedas;

    [Header("Sistema de vidas")]
    public int vidas = 3;
    public TMP_Text textoVidas;

    [Header("Proteccion del jugador")]
    public float tiempoInvulnerabilidad = 1.5f;

    [Header("Pantalla Game Over")]
    public GameObject textoGameOver;
    public GameObject botonReiniciar;

    private float ultimoGolpe = -10f;
    private bool juegoTerminado = false;

    private void Awake()
    {
        instancia = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        ActualizarTextoMonedas();
        ActualizarTextoVidas();

        if (textoGameOver != null)
        {
            textoGameOver.SetActive(false);
        }

        if (botonReiniciar != null)
        {
            botonReiniciar.SetActive(false);
        }
    }

    public void AgregarMoneda()
    {
        if (juegoTerminado)
        {
            return;
        }

        monedas++;
        ActualizarTextoMonedas();

        Debug.Log("Monedas recolectadas: " + monedas);
    }

    public void QuitarVida()
    {
        if (juegoTerminado || vidas <= 0)
        {
            return;
        }

        if (Time.time - ultimoGolpe < tiempoInvulnerabilidad)
        {
            return;
        }

        ultimoGolpe = Time.time;
        vidas--;

        ActualizarTextoVidas();

        Debug.Log("Vidas restantes: " + vidas);

        if (vidas <= 0)
        {
            TerminarJuego();
        }
    }

    private void TerminarJuego()
    {
        juegoTerminado = true;

        Debug.Log("¡GAME OVER! El jugador se quedó sin vidas.");

        if (textoGameOver != null)
        {
            textoGameOver.SetActive(true);
        }

        if (botonReiniciar != null)
        {
            botonReiniciar.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void ReiniciarJuego()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void ActualizarTextoMonedas()
    {
        if (textoMonedas != null)
        {
            textoMonedas.text = "Monedas: " + monedas;
        }
    }

    private void ActualizarTextoVidas()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas;
        }
    }
}
