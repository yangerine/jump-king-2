using UnityEngine;

public class GroundCheckVisualizer : MonoBehaviour
{
    public Transform groundCheck;
    public LayerMask groundLayer;

    // Store parameters so Gizmos and Physics2D stay in sync
    private readonly Vector2 capsuleSize = new Vector2(0.8f, 0.05f);
    private readonly CapsuleDirection2D capsuleDirection = CapsuleDirection2D.Horizontal;
    private readonly float capsuleAngle = 0f;

    private void FixedUpdate()
    {
        bool isGrounded = Physics2D.OverlapCapsule(
            groundCheck.position,
            capsuleSize,
            capsuleDirection,
            capsuleAngle,
            groundLayer
        );
    }

    private void OnDrawGizmos()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        DrawCapsule2D(groundCheck.position, capsuleSize, capsuleDirection, capsuleAngle);
    }

    public static void DrawCapsule2D(Vector2 point, Vector2 size, CapsuleDirection2D direction, float angle)
    {
        // Rotate and position the Gizmos matrix to match the 2D angle
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(point, Quaternion.Euler(0, 0, angle), Vector3.one);

        if (direction == CapsuleDirection2D.Horizontal)
        {
            // If width <= height, Unity treats it as a circle of diameter 'height'
            float radius = size.y * 0.5f;
            float offset = Mathf.Max(0f, (size.x - size.y) * 0.5f);

            Vector3 leftCenter = new Vector3(-offset, 0f, 0f);
            Vector3 rightCenter = new Vector3(offset, 0f, 0f);

            Gizmos.DrawWireSphere(leftCenter, radius);
            Gizmos.DrawWireSphere(rightCenter, radius);

            // Top and bottom tangent lines
            Gizmos.DrawLine(leftCenter + Vector3.up * radius, rightCenter + Vector3.up * radius);
            Gizmos.DrawLine(leftCenter + Vector3.down * radius, rightCenter + Vector3.down * radius);
        }
        else // CapsuleDirection2D.Vertical
        {
            // If height <= width, Unity treats it as a circle of diameter 'width'
            float radius = size.x * 0.5f;
            float offset = Mathf.Max(0f, (size.y - size.x) * 0.5f);

            Vector3 topCenter = new Vector3(0f, offset, 0f);
            Vector3 bottomCenter = new Vector3(0f, -offset, 0f);

            Gizmos.DrawWireSphere(topCenter, radius);
            Gizmos.DrawWireSphere(bottomCenter, radius);

            // Left and right tangent lines
            Gizmos.DrawLine(topCenter + Vector3.left * radius, bottomCenter + Vector3.left * radius);
            Gizmos.DrawLine(topCenter + Vector3.right * radius, bottomCenter + Vector3.right * radius);
        }

        Gizmos.matrix = oldMatrix;
    }
}
