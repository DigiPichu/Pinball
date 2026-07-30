using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GoodBox"))
        {
            gameManager.AddScore(1);
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("BadBox"))
        {
            gameManager.TakeDamage(1);
            Destroy(collision.gameObject);
        }
    }
}
