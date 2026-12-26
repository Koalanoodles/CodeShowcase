using UnityEngine;

public class PushableBox : MonoBehaviour
{
    public float pushForce = 8f;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    public void PushBox(Vector3 dir)
    {
        dir = dir.normalized;
        rb.AddForce(dir * pushForce, ForceMode2D.Impulse);
    }
}
