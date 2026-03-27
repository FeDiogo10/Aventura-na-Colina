using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] Vector2 startTouchPosition;
    [SerializeField] Vector2 swipeDirection;
    [SerializeField] public float velocidade = 5f;
    public string inimigoTag = "Enemy";
    public GameObject GameOverPanel;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour é criado
    void Start()
    {

        rb = GetComponent<Rigidbody>();
    }

    // Update é chamado uma vez por frame
    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                startTouchPosition = touch.position;
            }

            if (touch.phase == TouchPhase.Moved)
            {
                Vector2 currentTouch = touch.position;

                swipeDirection = currentTouch - startTouchPosition;

                Vector3 move = new Vector3(Mathf.Sign(swipeDirection.x), 0, 0);

                float direction = Mathf.Sign(swipeDirection.x);
                rb.linearVelocity = new Vector3(direction * velocidade, 0, 0);
            }
        }
        else
        {
            rb.linearVelocity = new Vector3(0, 0, 0);
        }

    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))//codigo para quando encostar no inimigo
        {
            
            // Encontra o script Interefaces e ativa o Game Over automático
            Interefaces autoReset = FindAnyObjectByType<Interefaces>();
            if (autoReset != null)
            {
                autoReset.AtivarGameOver();
            }

            //Time.timeScale = 0f;//para o tempo do jogo
        }
    }
    /* public void ReiniciarJogo()
     {
         Debug.Log("Botão clicado!");
         Time.timeScale = 1f; //despausa o tempo
         SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reinicia a cena atual
     }*/
}