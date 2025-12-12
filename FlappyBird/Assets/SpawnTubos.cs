using UnityEngine;

public class SpawnTubos : MonoBehaviour
{
    public GameObject TubosPrefab;
    public float variacionAltura = 5;
    private float IntervaloSpawn = 4;
    private float temporizador = 0;

    void Update()
    {
        if (temporizador < IntervaloSpawn)
        {
            temporizador += Time.deltaTime;
        }
        else
        {
            SpawnTubo();
            temporizador = 0;
        }
    }

    void SpawnTubo()
    {
        float posicionMasBaja = transform.position.y - variacionAltura;
        float posicionMasAlta = transform.position.y + variacionAltura;

        float alturaRandom = Random.Range(posicionMasBaja, posicionMasAlta);

        Vector3 posicionAleatoria = new Vector3(transform.position.x, alturaRandom, 0);

        Instantiate(TubosPrefab, posicionAleatoria, transform.rotation);
    }
}
