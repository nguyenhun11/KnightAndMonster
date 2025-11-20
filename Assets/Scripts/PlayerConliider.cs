using UnityEngine;

public class PlayerConliider : MonoBehaviour
{
    private GameManager gameManager;
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            gameManager.AddScore(1);
            //Debug.Log("HitCoin");
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Trap"))
        {
            //Debug.Log("Trap");
            gameManager.GameOver();
        }
        else if (collision.CompareTag("Enemies"))
        {
            gameManager.GameOver();
        }
        else if (collision.CompareTag("Key"))
        {
            
            gameManager.WinGame();
        }
        else if (collision.CompareTag("OverLevel"))
        {
            gameManager.GameOver();
        }
        else if (collision.CompareTag("KillMonster"))
        {
            Destroy(collision.transform.parent.gameObject);
        }
    }
}
    