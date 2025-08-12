using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    float speed = 2f;
    float jump = 8f;
    bool grounded;

    void Start()
    {

    }

    void Update()
    {
        PlayerMove();
        
    }

    void PlayerMove()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        Vector2 jumpAxis = new Vector2(0, 1);
        Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();

        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
           rb.linearVelocity = jumpAxis * jump;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Chao"))
        {
            grounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Chao"))
        {
            grounded = false;
        }
    }
}
   