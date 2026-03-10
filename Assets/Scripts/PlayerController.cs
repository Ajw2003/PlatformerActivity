using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f; // speed used for left to right movement
    public float jumpForce = 20f;//you want jump force to be seperate from speed, it feels better at a higher value than speed does.
    
    private Rigidbody2D rb2D;//reference to the rigidbody on this object
    private bool isGrounded;//used for a ground check to prevent being able to jump infinitely
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();//assign a reference i.e. give directions and say hey just so you know this rb2D you're looking for it's right here.
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))// if A key pressed add force in the left direction and multiply it by an integer value i.e. speed
        {
            rb2D.AddForce(Vector2.left * speed);
        }

        if (Input.GetKey(KeyCode.D))// if D key pressed add force in the Right direction and multiply it by an integer value i.e. speed
        {
            rb2D.AddForce(Vector2.right * speed);
        }

        if (Input.GetKey(KeyCode.Space))// if Space key pressed add force in the up direction and multiply it by an integer value i.e. jumpForce
        {
            if(!isGrounded) return; // ! means not so if not grounded then return, essentailly saying stop here do nothing if you're not grounded
            rb2D.AddForce(Vector2.up * jumpForce);
            isGrounded = false;// set grounded to false to say you have jumped and are in the air
        }
    }

    private void OnCollisionEnter2D(Collision2D other)// when colliding with another object do these things listed inside the {} below
    {
        isGrounded  = true;// set grounded to true to say hey i touched the ground now I am grounded again
    }
}
