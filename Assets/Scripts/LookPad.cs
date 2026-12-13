using UnityEngine;
using UnityEngine.EventSystems;

/// Transparent full-screen (right half) Image. Dragging rotates the camera.
public class LookPad : MonoBehaviour, IDragHandler
{
    public void OnDrag(PointerEventData e) { InputHub.Look += e.delta; }
}
