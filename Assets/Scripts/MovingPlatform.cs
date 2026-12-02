using System.Collections;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Points")]
    public Transform pointA;
    public Transform pointB;

    [Header("Movement")]
    public float speed = 2f;
    public float waitTime = 0f;

    private Transform targetPoint;
    private bool isWaiting;

    // --- Platform Delta ---
    private Vector3 lastPosition;
    public Vector3 DeltaMovement { get; private set; }

    // --- Player binding ---
    private CharController currentPlayer;

    void Start()
    {
        transform.position = pointA.position;
        targetPoint = pointB;

        lastPosition = transform.position;
    }

    void LateUpdate()
    {
        DeltaMovement = transform.position - lastPosition;
        lastPosition = transform.position;
    }

    void Update()
    {
        if (!isWaiting)
            MovePlatform();
    }

    void MovePlatform()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPoint.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.01f)
        {
            StartCoroutine(SwitchTarget());
        }
    }

    IEnumerator SwitchTarget()
    {
        isWaiting = true;

        if (waitTime > 0)
            yield return new WaitForSeconds(waitTime);

        targetPoint = (targetPoint == pointA) ? pointB : pointA;

        isWaiting = false;
    }

    // ---------------- PLATFORM BINDING ----------------

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        currentPlayer = other.GetComponent<CharController>();

        if (currentPlayer != null)
        {
            // SmoothMoveTrigger ile aynı mantık:
            currentPlayer.SetPlatform(this);
            other.transform.SetParent(transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        CharController cc = other.GetComponent<CharController>();

        if (cc != null && cc == currentPlayer)
        {
            cc.ClearPlatform(this);
            other.transform.SetParent(null);
            currentPlayer = null;
        }
    }
}