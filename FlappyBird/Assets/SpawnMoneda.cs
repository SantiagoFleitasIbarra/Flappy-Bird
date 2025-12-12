using UnityEngine;

public class SpawnMoneda : MonoBehaviour
{
    public GameObject MonedaPrefab;
    public float variacionAltura = 5;
    private float IntervaloSpawn = 8;
    private float temporizador = 0;

    void Update()
    {
        if (temporizador < IntervaloSpawn)
        {
            temporizador += Time.deltaTime;
        }
        else
        {
            SpawnMonedas();
            temporizador = 0;
        }
    }

    void SpawnMonedas()
    {
        float posicionMasBaja = transform.position.y - variacionAltura;
        float posicionMasAlta = transform.position.y + variacionAltura;

        float alturaRandom = Random.Range(posicionMasBaja, posicionMasAlta);

        Vector3 posicionAleatoria = new Vector3(transform.position.x, alturaRandom, 0);

        Instantiate(MonedaPrefab, posicionAleatoria, transform.rotation);
    }
}
