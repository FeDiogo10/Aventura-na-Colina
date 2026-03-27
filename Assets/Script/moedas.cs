using UnityEngine;
using UnityEngine.SceneManagement;

public class moedas : MonoBehaviour
{
    public int pontos = 1;
    private Score Score;
    public float velocidadeQueda = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Score = FindAnyObjectByType<Score>();
        
    }

    void Update()
    {
        transform.Translate(Vector3.down * velocidadeQueda * Time.deltaTime);
    }
    // Update is called once per frame
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
        
        if(collision.gameObject.CompareTag("Player"))
        {

            if (Score != null)
                Score.addpontos(pontos);

            Destroy(gameObject);
            
        }
    }
}
