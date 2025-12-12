using UnityEngine;

public class MonedaScript : MonoBehaviour
{
    private float VelocidadMoneda = 5;
    private float zonaMuerte = -45;
    void Update()
    {
        transform.position += Vector3.left * VelocidadMoneda * Time.deltaTime;

        if (transform.position.x < zonaMuerte)
        {
            Destroy(gameObject);
        }
    }
}
