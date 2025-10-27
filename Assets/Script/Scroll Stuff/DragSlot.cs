using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragSlot : MonoBehaviour, IDropHandler
{
    public DragableObject currentObjectInSlot; // Only one object per slot

    public void OnDrop(PointerEventData eventData)
    {
        DragableObject droppedObject = eventData.pointerDrag?.GetComponent<DragableObject>();
        if (droppedObject != null && currentObjectInSlot == null)
        {
            AssignObjectToSlot(droppedObject);
        }
    }
    public void AssignObjectToSlot(DragableObject draggableObject)
    {
        if (currentObjectInSlot != null)
        {
            Debug.LogError("Slot already occupied!");
            return;
        }

        currentObjectInSlot = draggableObject;
        draggableObject.transform.position = transform.position; // Snap object to the slot
        draggableObject.currentSlot = this; // Link object to this slot
        Debug.Log("Object assigned to slot.");
    }

    public void ClearSlot()
    {
        if (currentObjectInSlot != null)
        {
            Debug.Log("Slot cleared.");
            currentObjectInSlot = null;
        }
    }
}
