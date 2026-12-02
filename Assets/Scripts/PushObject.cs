using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PushObject : MonoBehaviour
{
    public float pushMultiplier = 1f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.mass = 1;
        rb.linearDamping = 2f;
        rb.angularDamping = 4f;

        rb.constraints =
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
    }

    public void Push(Vector3 direction, float force)
    {
        rb.AddForce(direction * force * pushMultiplier, ForceMode.Force);
    }
}