using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject Coinprefab;
    public GameObject Enemieprefab;
    public float intervalospawn = 1.5f;
    public Vector3 areaMin;
    public Vector3 areaMax;

    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer > intervalospawn)// verifica se o intervalo ja acabou para rodar o codigo abaixo
        {
            spawnerinimigo();
            timer = 0f;
        }
    }
    void spawnerinimigo()
    {
        for (int i = 0; i < 1; i++) // loop para spawnar 2 objetos
        {
            // escolhe aleatoriamente qual objeto vai nascer
            GameObject prefabEscolhido = (Random.value < 0.5f) ? Coinprefab : Enemieprefab;

            // gera posição aleatória
            Vector3 pos = new Vector3(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y),
                Random.Range(areaMin.z, areaMax.z)
            );

            
            Instantiate(prefabEscolhido, pos, Quaternion.identity);
        }
    }
}
