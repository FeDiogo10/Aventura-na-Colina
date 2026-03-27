using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void IniciarJogo()
    {
        Debug.Log("Jogo aberto");
        SceneManager.LoadScene("Game");
    }

    public void SairJogo()
    {
        Application.Quit();
        Debug.Log("Jogo fechado");
    }
}
