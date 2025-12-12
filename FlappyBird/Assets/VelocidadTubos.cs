using UnityEngine;
using UnityEngine.Rendering;

public class VelocidadTubos : MonoBehaviour
{
    private float VelocidadTubo = 5;
    private float zonaMuerte = -45;
    void Update()
    {
        transform.position += Vector3.left * VelocidadTubo * Time.deltaTime;

        if (transform.position.x < zonaMuerte)
        {
            Destroy(gameObject);
        }
    }
}
