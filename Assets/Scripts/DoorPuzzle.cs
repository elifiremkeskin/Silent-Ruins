using System.Collections;
using TMPro;
using UnityEngine;

public class DoorPuzzle : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI valueText;
    public TextMeshProUGUI warningText;
    public GameObject puzzlePanel;

    private int value;
    private bool playerInside = false;
    private Coroutine warningCoroutine;

    private void Start()
    {
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            ReadValueFromText();

            if (value == 9)
            {
                Destroy(gameObject);
                puzzlePanel.SetActive(true);
            }
            else
            {
                if (warningCoroutine != null)
                {
                    StopCoroutine(warningCoroutine);
                }

                warningCoroutine = StartCoroutine(ShowWarning());
            }
        }
    }

    private IEnumerator ShowWarning()
    {
        if (warningText == null)
            yield break;

        warningText.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        warningText.gameObject.SetActive(false);
        warningCoroutine = null;
    }

    private void ReadValueFromText()
    {
        if (valueText == null)
            return;

        string text = valueText.text.Replace("x", "");

        if (!int.TryParse(text, out value))
        {
            value = 0;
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