using UnityEngine;

public class DoodleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float sideForce = 5f;

    private Rigidbody2D rb;

    int playerLayer;
    int flyingLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        playerLayer = LayerMask.NameToLayer("Player");
        flyingLayer = LayerMask.NameToLayer("Flying");
    }

    void Update()
    {
        MoveSides();
        UpdateLayerByVelocity();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Solo rebota si está cayendo
        if (collision.gameObject.CompareTag("Ground") && rb.linearVelocity.y <= 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            gameObject.layer = flyingLayer;
        }

        if (collision.gameObject.CompareTag("Jetpack"))
        {
            gameObject.layer = flyingLayer;
        }
    }

    void UpdateLayerByVelocity()
    {
        // Cuando empieza a caer, vuelve a Player
        if (rb.linearVelocity.y <= 0f)
        {
            gameObject.layer = playerLayer;
        }
    }

    void MoveSides()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * sideForce, rb.linearVelocity.y);
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
