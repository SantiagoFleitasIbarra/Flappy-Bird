using UnityEngine;

public class ZonaDelMedioScript : MonoBehaviour
{
    public GameManagerScipt gameManagerScipt;
    void Start()
    {
        gameManagerScipt = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManagerScipt>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameManagerScipt.SumarPuntaje(1);
    }
}
