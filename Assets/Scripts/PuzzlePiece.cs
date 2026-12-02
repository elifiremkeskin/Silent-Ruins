using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PuzzlePiece : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("Target")]
    public RectTransform targetSlot;

    [Header("Settings")]
    public float snapDistance = 30f;

    [HideInInspector]
    public bool IsPlaced = false;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Vector2 startPosition;

    public PuzzleManager manager;

    private bool canDrag = true;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        startPosition = rectTransform.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!canDrag || IsPlaced)
            return;

        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!canDrag || IsPlaced)
            return;

        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!canDrag || IsPlaced)
            return;

        canvasGroup.blocksRaycasts = true;

        float distance = Vector2.Distance(
            rectTransform.anchoredPosition,
            targetSlot.anchoredPosition);

        if (distance <= snapDistance)
        {
            rectTransform.anchoredPosition = targetSlot.anchoredPosition;

            IsPlaced = true;
            canDrag = false;

            manager.CheckPuzzle();
        }
        else
        {
            rectTransform.anchoredPosition = startPosition;
        }
    }

    public void DisableDrag()
    {
        canDrag = false;
    }
}