using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    public float hitForce = 5f;

    private Rigidbody2D ballRigidbody;
    private bool touchingPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballRigidbody = GetComponent<Rigidbody2D>();
        transform.localScale = new Vector3(5, 5, 5);
    }

    // Update is called once per frame
    void Update()
    {   // Ball kick mechanic
        // Check for collision with the player
        Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.8f); // Check for collision with the player using a circle overlap
        bool playerIsTouching = hit != null && hit.CompareTag("Player"); // Check if the player is touching the ball with a tag of "Player"

        if (playerIsTouching && !touchingPlayer) // If the player is touching the ball apply a force to the ball in the opposite direction of the player
        {
            Vector2 direction = (Vector2)(transform.position - hit.bounds.center).normalized;
           
            ballRigidbody.AddForce(direction * hitForce, ForceMode2D.Impulse);
        }

        touchingPlayer = playerIsTouching; // Update the touching state for the next frame
    }
    
}
