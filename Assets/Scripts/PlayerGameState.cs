using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerGameState : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerBallController playerController;
    private bool gameEnded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerController = GetComponent<PlayerBallController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameEnded) return;

        if (other.CompareTag("Finish"))
        {
            gameEnded = true;

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.bodyType = RigidbodyType2D.Static;
            }

            if (playerController != null)
            {
                playerController.enabled = false;
            }

            Debug.Log("You Win!");
        }

        if (other.CompareTag("Hazard") || other.CompareTag("LoseZone"))
        {
            gameEnded = true;
            Debug.Log("You Lose!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}