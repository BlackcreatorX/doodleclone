using UnityEngine;

public class DoodleController : MonoBehaviour
{
//Doodle jump controller
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float SideForce = 5f;
    [SerializeField] private LayerMask NormalLayer;
    [SerializeField] private LayerMask FliyingLayer;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        MoveSides();
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Jump when colliding with a platform
        if (collision.gameObject.CompareTag("Ground"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        if (collision.gameObject.CompareTag("Jetpack"))
        {
           this.gameObject.layer = LayerMask.NameToLayer("FlyingDoodle");
        }
      
    }

    void MoveSides()
    {
        
    // Move left and right
            float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * SideForce, rb.linearVelocity.y);

    } 

    void die()
    {
        Destroy(this.gameObject);

    }
   
}
