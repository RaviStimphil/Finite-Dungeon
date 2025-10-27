using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragableObject : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Vector2 originalPosition;
    public DragSlot currentSlot;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        originalPosition = rectTransform.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Picked up item.");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentSlot != null)
        {
            currentSlot.ClearSlot(); // Clear the current slot
            currentSlot = null; // Reset the reference
        }

        canvasGroup.blocksRaycasts = false;
        Debug.Log("Begin Drag");
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; // Re-enable raycasts
        Debug.Log("End Drag");

        // Use a coroutine to delay the check for slot status
        StartCoroutine(DelayedSlotCheck());
    }

    private IEnumerator DelayedSlotCheck()
    {
        // Wait until the next frame for OnDrop to process
        yield return null;

        // Check if the object is still not assigned to a slot
        if (currentSlot == null)
        {
            Debug.Log("No valid slot. Returning to original position.");
            rectTransform.anchoredPosition = originalPosition;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // If the object is not dropped on a slot, reset its position
        if (/*eventData.pointerCurrentRaycast.gameObject == null ||
            eventData.pointerCurrentRaycast.gameObject.GetComponent<DragSlot>() == */0 == 0)
        {
            rectTransform.anchoredPosition = originalPosition;
        }
    }

    public void ResetPosition()
    {
        rectTransform.anchoredPosition = originalPosition;
    }
}
