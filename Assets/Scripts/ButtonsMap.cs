using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonsMap : MonoBehaviour
{
    [Header("Move List")]
    public List<MoveData> moveList = new();

    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotateSpeed = 5f;

    private bool playerInside = false;

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            MoveObjects();
        }
    }

    private void MoveObjects()
    {
        foreach (MoveData data in moveList)
        {
            if (data.targetObject == null)
                continue;

            if (data.isMoving)
                continue;

            data.currentIndex++;

            if (data.currentIndex >= data.transform.Length)
                data.currentIndex = 0;

            StartCoroutine(MoveRoutine(data));
        }
    }

    private IEnumerator MoveRoutine(MoveData data)
    {
        data.isMoving = true;

        Transform target = data.transform[data.currentIndex];

        while (Vector3.Distance(data.targetObject.transform.position, target.position) > 0.02f)
        {
            data.targetObject.transform.position = Vector3.MoveTowards(
                data.targetObject.transform.position,
                target.position,
                moveSpeed * Time.deltaTime);

            data.targetObject.transform.rotation = Quaternion.Slerp(
                data.targetObject.transform.rotation,
                target.rotation,
                rotateSpeed * Time.deltaTime);

            yield return null;
        }

        data.targetObject.transform.SetPositionAndRotation(
            target.position,
            target.rotation);

        data.isMoving = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }
}