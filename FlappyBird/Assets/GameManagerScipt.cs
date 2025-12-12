using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerScipt : MonoBehaviour
{
    public int puntajeActual = 0;
    public Text puntajeTexto;
    public Text mejorPuntaje;
    public GameObject PerdisteCanvas;
    
    public void SumarPuntaje(int score)
    {
        puntajeActual = puntajeActual + score;
        puntajeTexto.text = puntajeActual.ToString();
    }

    public void ReiniciarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameOver()
    {
        SalvarMejorPuntaje();
        int puntajeMasAlto = PlayerPrefs.GetInt("PuntajeMasAlto", 0);
        mejorPuntaje.text = "El puntaje más alto fue: " + puntajeMasAlto.ToString();
        PerdisteCanvas.SetActive(true);
    }

    public void SalvarMejorPuntaje()
    {
        int puntajeMasAlto = PlayerPrefs.GetInt("PuntajeMasAlto", 0);
        if (puntajeActual > puntajeMasAlto)
        {
            PlayerPrefs.SetInt("PuntajeMasAlto", puntajeActual);
            PlayerPrefs.Save();
        }    
    }
}
