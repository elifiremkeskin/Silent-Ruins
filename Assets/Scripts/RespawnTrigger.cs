using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RespawnObject
{
    public GameObject prefab;
    public GameObject currentObject;
    public Transform spawnPoint;
}

public class RespawnTrigger : MonoBehaviour
{
    [Header("Respawn Objects")]
    public List<RespawnObject> objects = new List<RespawnObject>();

    private bool playerInside = false;

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            RespawnAll();
        }
    }

    private void RespawnAll()
    {
        foreach (RespawnObject obj in objects)
        {
            if (obj.currentObject != null)
            {
                Destroy(obj.currentObject);
            }

            obj.currentObject = Instantiate(
                obj.prefab,
                obj.spawnPoint.position,
                obj.spawnPoint.rotation
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}