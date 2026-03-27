using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class Interefaces : MonoBehaviour
{
    public GameObject gameOverPanel; // painel do game over
    public Text contadorTexto;       // texto para mostrar a contagem
    public float contagemInicial = 7f; // segundos até resetar
    public float tempoVivo = 0f;
    public Text tempoTexto;

    private bool jogadorVivo = true;

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (jogadorVivo)
        {
            tempoVivo += Time.deltaTime;

            if (tempoTexto != null)
                tempoTexto.text = "Tempo: " + tempoVivo.ToString("F1") + "s";
        }
    }

    // Chame essa função quando o player morrer
    public void AtivarGameOver()
    {
        jogadorVivo = false;


        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Congela o jogo
        Time.timeScale = 0f;

    }
    public void Resetar()
    {
        StartCoroutine(ContagemRegressiva(contagemInicial));
    }

    private IEnumerator ContagemRegressiva(float tempo)
    {
        float tempoRestante = tempo;

        while (tempoRestante > 0f)
        {
            // Atualiza o texto da contagem
            if (contadorTexto != null)
                contadorTexto.text = "Resetando em " + Mathf.CeilToInt(tempoRestante).ToString() + "s";

            // Reduz o tempo, mesmo com Time.timeScale = 0
            tempoRestante -= Time.unscaledDeltaTime;

            yield return null;
        }

        // Reinicia a cena
        Time.timeScale = 1f; // despausa o jogo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        tempoVivo = 0f;
    }
    public void SairJogo()
    {
        Debug.Log("Jogo fechado"); // esse codigo vc usa para saber que fechou sem ter que rodar a build
        Application.Quit();        // Fecha o jogo no build
    }
}