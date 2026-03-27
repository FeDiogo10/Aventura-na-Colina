using UnityEngine;
using UnityEngine.UI;
public class Score : MonoBehaviour
{
    public int pontuacao = 0;
    public Text pontuacaotexto;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PontuacaoUI();
    }

    // Update is called once per frame
    public void addpontos(int Pontos)
    {
        pontuacao += Pontos;
        PontuacaoUI();
    }
    void PontuacaoUI()
    {
        if (pontuacaotexto != null)
            pontuacaotexto.text = "Score: " + pontuacao;
    }
}
