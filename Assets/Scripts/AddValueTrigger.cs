using TMPro;
using UnityEngine;

public class AddValueTrigger : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI valueText;

    [Header("Settings")]
    public int addAmount = 3;

    private int value;
    private bool playerInside = false;

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            ReadValueFromText();
            value += addAmount;
            UpdateText();
        }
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

    private void UpdateText()
    {
        if (valueText != null)
        {
            valueText.text = value + "x";
            Destroy(gameObject);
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