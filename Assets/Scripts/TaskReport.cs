using UnityEngine;

public class TaskReport : MonoBehaviour
{
    public GameObject taskReportUI;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            taskReportUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            taskReportUI.SetActive(false);
        }
    }
}
