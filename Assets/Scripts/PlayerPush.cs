using UnityEngine;

public class PlayerPush : MonoBehaviour
{
    public float pushForce = 8f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        PushObject pushObject = hit.collider.GetComponent<PushObject>();

        if (pushObject == null)
            return;

        Vector3 direction = hit.moveDirection;
        direction.y = 0;

        pushObject.Push(direction.normalized, pushForce);
    }
}