using UnityEngine;

public class inimigos : MonoBehaviour
{
    public float velocidadeQueda = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void Update()
    {
        transform.Translate(Vector3.down * velocidadeQueda * Time.deltaTime);
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
}
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
