
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void Jugar()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Level1");
    }

    public void Salir()
    {
        Debug.Log("Cerrando el videojuego...");

        Application.Quit();
    }
}
