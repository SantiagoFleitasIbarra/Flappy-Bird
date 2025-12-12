using UnityEngine;

public class PajaroScript : MonoBehaviour
{
    public Rigidbody2D pajaro;
    public GameManagerScipt gameManagerScipt;
    private bool PajaroEstaVivo = true;
    void Update()
    {
        if (PajaroEstaVivo && Input.GetKeyDown(KeyCode.Space))
        {
            pajaro.linearVelocity = new Vector2(0, 5);
        }
        FueraDePantalla();
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "coin")
        {
            gameManagerScipt.SumarPuntaje(5);
            Destroy(collision.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PajaroEstaVivo = false;
        gameManagerScipt.GameOver();
    }

    void FueraDePantalla()
    {
        Vector3 posicion = Camera.main.WorldToViewportPoint(pajaro.position);
        if (posicion.y < 0 || posicion.y > 1)
        {
            gameManagerScipt.GameOver();
        }
    }
}
