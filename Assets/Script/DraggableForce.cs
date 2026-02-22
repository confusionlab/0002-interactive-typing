using UnityEngine;

public class DraggableByForce : MonoBehaviour
{
    public float forceMultiplier = 10f;
    public float dampingFactor = 5f;
    private Rigidbody2D rb;
    private bool dragging = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnMouseDown()
    {
        dragging = true;
    }

    void OnMouseUp()
    {
        dragging = false;
    }

    void Update()
    {
        if (dragging)
        {
            Vector2 targetPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = targetPos - rb.position;
            // Apply force toward the cursor with damping based on current velocity
            Vector2 force = direction * forceMultiplier - rb.linearVelocity * dampingFactor;
            rb.AddForce(force);
        }
    }
}