using UnityEngine;
using System.Collections;

public class PlatformFall : MonoBehaviour
{
    [Header("Checkpoint")]
    public Transform checkPoint;

    [Header("Fall Settings")]
    public float fallSpeed = 5f;

    private bool hasFallen = false;
    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void OnTriggerExit(Collider other)
    {
        if (hasFallen)
            return;

        if (other.CompareTag("Player"))
        {
            CharController controller = other.GetComponent<CharController>();

            if (controller != null)
            {
                controller.checkPoint = checkPoint;
            }

            hasFallen = true;
            StartCoroutine(FallPlatform());
        }
    }

    private IEnumerator FallPlatform()
    {
        while (transform.position.y > startPosition.y - 10f)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}