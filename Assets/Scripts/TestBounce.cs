using UnityEngine;

public class TestBounce : MonoBehaviour
{
    [SerializeField] private float incomingLength = 3f;
    [SerializeField] private float reflectionLength = 5f;
    [SerializeField] private float normalLength = 2f;
    [SerializeField] private float debugDuration = 5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D contact = collision.GetContact(0);

        Vector2 hitPoint = contact.point;
        Vector2 normal = contact.normal.normalized;

        // Incoming velocity
        Vector2 incoming = collision.relativeVelocity.normalized; //lay diem contact giua 2 colliders

        if (collision.relativeVelocity.sqrMagnitude < 0.0001f)
            return;     

        // Calculate reflected direction
        Vector2 reflected = -Vector2.Reflect(incoming, normal);



        // Draw incoming direction (Red)
        Debug.DrawRay(
            hitPoint,
            incoming * incomingLength,
            Color.red,
            debugDuration
        );

        // Draw wall normal (Blue)
        Debug.DrawRay(
            hitPoint,
            normal * normalLength,
            Color.blue,
            debugDuration
        );

        // Draw reflected direction (Green)
        Debug.DrawRay(
            hitPoint,
            reflected * reflectionLength,
            Color.green,
            debugDuration
        );

        Debug.Log($"Incoming: {incoming}");
        Debug.Log($"Normal: {normal}");
        Debug.Log($"Reflected: {reflected}");
    }
}
