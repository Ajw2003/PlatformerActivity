using UnityEngine;

public class HarderPlayerController : MonoBehaviour
{
    public float speed = 8f;
    public float jumpForce = 20f;
    
    private Rigidbody2D rb2D;
    private BoxCollider2D boxCollider2D;
    private bool isGrounded;//used for a ground check to prevent being able to jump infinitely
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (boxCollider2D == null)
        {
            boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
        }
        if (rb2D == null)
        {
            rb2D = gameObject.AddComponent<Rigidbody2D>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            var leftVelocity = Vector2.left * speed;
            rb2D.linearVelocity = new  Vector2(leftVelocity.x, rb2D.linearVelocity.y);
        }

        if (Input.GetKey(KeyCode.D))
        {
            var rightVelocity = Vector2.right * speed;
            rb2D.linearVelocity = new Vector2(rightVelocity.x, rb2D.linearVelocity.y);
        }

        if (Input.GetKey(KeyCode.Space))
        {
            if (isGrounded)
            {
                var jumpVelocity = Vector2.up * jumpForce;
                rb2D.linearVelocity = new   Vector2(rb2D.linearVelocity.x, jumpVelocity.y);
                isGrounded = false;
            }
        }
        
    }
    private void OnCollisionEnter2D(Collision2D other)// when colliding with another object do these things listed inside the {} below
    {
        isGrounded  = true;// set grounded to true to say hey i touched the ground now I am grounded again
    }
}