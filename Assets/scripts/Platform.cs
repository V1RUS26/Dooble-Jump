using UnityEngine;

public class Platform : MonoBehaviour
{
    public float jumpForce = 22f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.relativeVelocity.y > -0.5f) return;

        Rigidbody2D rb = collision.collider.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            // Звук прыжка
            Player player = collision.collider.GetComponent<Player>();
            if (player != null)
                player.PlayJumpSound();
        }
    }
}