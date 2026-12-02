using UnityEngine;

public class StopPanel : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;

    private bool isPaused = false;

    private void Start()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        // Her ihtimale karþý oyun duruyorken obje kapanýrsa zamaný normale döndür.
        Time.timeScale = 1f;
    }
}