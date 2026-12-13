using UnityEngine;
using UnityEngine.EventSystems;

/// Put on a UI Image (raycast target ON, pivot centre). 'handle' is a child Image.
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    public float radius = 60f;
    RectTransform area;

    void Awake() { area = (RectTransform)transform; }
    public void OnPointerDown(PointerEventData e) { OnDrag(e); }

    public void OnDrag(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out var p);
        p = Vector2.ClampMagnitude(p, radius);
        handle.anchoredPosition = p;
        InputHub.Move = p / radius;
    }

    public void OnPointerUp(PointerEventData e)
    {
        handle.anchoredPosition = Vector2.zero;
        InputHub.Move = Vector2.zero;
    }
}
