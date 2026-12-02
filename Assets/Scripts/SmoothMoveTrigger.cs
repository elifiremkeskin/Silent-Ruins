using System.Collections;
using UnityEngine;

public class SmoothMoveTrigger : MonoBehaviour
{
    [Header("Movement")]
    public GameObject objectToMove;
    public Transform targetPoint;

    public float moveSpeed = 3f;
    public float delay = 0.2f;

    private Vector3 startPosition;
    private bool isMoving = false;

    private Coroutine moveRoutine;

    // Platform delta (CharacterController için)
    private Vector3 lastPosition;
    public Vector3 DeltaMovement { get; private set; }

    private void Start()
    {
        startPosition = objectToMove.transform.position;
        lastPosition = startPosition;
    }

    private void LateUpdate()
    {
        DeltaMovement = objectToMove.transform.position - lastPosition;
        lastPosition = objectToMove.transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        CharController cc = other.GetComponent<CharController>();
        if (cc != null)
            cc.SetPlatform(this);

        // Girince target'a git
        StartMove(targetPoint.position);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        CharController cc = other.GetComponent<CharController>();
        if (cc != null)
            cc.ClearPlatform(this);

        // Çýkýnca start'a dön
        StartMove(startPosition);
    }

    private void StartMove(Vector3 destination)
    {
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        moveRoutine = StartCoroutine(MoveTo(destination));
    }

    private IEnumerator MoveTo(Vector3 destination)
    {
        yield return new WaitForSeconds(delay);

        isMoving = true;

        while (Vector3.Distance(objectToMove.transform.position, destination) > 0.01f)
        {
            objectToMove.transform.position = Vector3.MoveTowards(
                objectToMove.transform.position,
                destination,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        objectToMove.transform.position = destination;
        isMoving = false;
        moveRoutine = null;
    }
}