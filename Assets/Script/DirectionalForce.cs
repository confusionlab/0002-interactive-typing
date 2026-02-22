using UnityEngine;

public class ConstantForces : MonoBehaviour
{
    // Adjust these in the inspector
    public float upwardTorque = 0f;
    public float leftForce = 0f;
    public float rightForce = 0f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            Debug.LogError("No Rigidbody2D component found on this GameObject.");
    }

    void FixedUpdate()
    {
        // Apply constant torque for upward rotational motion
        rb.AddTorque(upwardTorque);

        // Apply constant force toward left
        rb.AddForce(Vector2.left * leftForce);

        // Apply constant force toward right
        rb.AddForce(Vector2.right * rightForce);
    }
}