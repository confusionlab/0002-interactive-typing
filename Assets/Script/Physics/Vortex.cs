using UnityEngine;

public class Vortex : MonoBehaviour
{
    public enum ForceFalloff { None, Linear, InverseSquare }

    [Header("Vortex Settings")]
    public float radius = 5f;
    public float tangentialForce = 10f;
    [Tooltip("1 for clockwise, -1 for counter-clockwise")]
    public float rotationDirection = 1f;

    [Header("Inward Force Settings")]
    public float inwardForce = 5f;
    public float maxForceDistance = 5f;
    public ForceFalloff forceFalloff = ForceFalloff.Linear;
    public ForceMode2D forceMode = ForceMode2D.Force;

    void FixedUpdate()
    {
        // Get all colliders within the maximum effect distance
        float detectionRadius = Mathf.Max(radius, maxForceDistance);
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

        foreach (Collider2D collider in colliders)
        {
            Rigidbody2D rb = collider.attachedRigidbody;
            if (rb != null && !rb.isKinematic)
            {
                Vector2 direction = rb.position - (Vector2)transform.position;
                float distance = direction.magnitude;

                // Apply tangential force within vortex radius
                if (distance > 0 && distance <= radius)
                {
                    Vector2 tangent = new Vector2(-direction.y, direction.x) * rotationDirection;
                    rb.AddForce(tangent.normalized * tangentialForce);
                }

                // Apply inward force within magnetic radius
                if (distance > 0 && distance <= maxForceDistance)
                {
                    float falloffFactor = CalculateFalloffFactor(distance, forceFalloff);
                    Vector2 inwardForceVector = -direction.normalized * inwardForce * falloffFactor;
                    rb.AddForce(inwardForceVector, forceMode);
                }
            }
        }
    }

    float CalculateFalloffFactor(float distance, ForceFalloff falloffType)
    {
        switch (falloffType)
        {
            case ForceFalloff.Linear:
                return 1 - (distance / maxForceDistance);
                
            case ForceFalloff.InverseSquare:
                return 1 / Mathf.Max(distance * distance, 0.0001f); // Avoid division by zero
                
            default: // None
                return 1;
        }
    }

    void OnDrawGizmosSelected()
    {
        // Draw vortex radius (cyan)
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
        
        // Draw inward force radius (yellow)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maxForceDistance);
    }
}