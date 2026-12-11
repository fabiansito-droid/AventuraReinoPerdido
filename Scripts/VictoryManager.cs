
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoryManager : MonoBehaviour
{
    [Header("Pantalla de victoria")]
    public GameObject panelVictoria;

    [Header("Mensaje de victoria")]
    public TMP_Text textoVictoria;
    public string mensajeVictoria = "¡NIVEL COMPLETADO!";

    [Header("Siguiente nivel")]
    public string siguienteNivel = "Level2";

    private bool nivelCompletado = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(false);
        }
    }

    public void CompletarNivel()
    {
        if (nivelCompletado)
        {
            return;
        }

        nivelCompletado = true;

        Debug.Log("¡NIVEL COMPLETADO!");

        if (textoVictoria != null)
        {
            textoVictoria.text = mensajeVictoria;
        }

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void IrAlSiguienteNivel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(siguienteNivel);
    }
}
