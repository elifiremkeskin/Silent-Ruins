using UnityEngine;

public class BalanceScale : MonoBehaviour
{
    public BalanceArea leftArea;
    public BalanceArea rightArea;

    public Transform balance;

    public float maxAngle = 20f;
    public float rotateSpeed = 3f;

    private void Update()
    {
        float difference = rightArea.TotalWeight - leftArea.TotalWeight;

        float targetAngle = Mathf.Clamp(difference * 5f, -maxAngle, maxAngle);

        Quaternion targetRotation =
            Quaternion.Euler(90, 90, targetAngle);

        balance.localRotation = Quaternion.Slerp(
            balance.localRotation,
            targetRotation,
            rotateSpeed * Time.deltaTime);
    }
}