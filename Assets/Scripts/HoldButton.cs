using UnityEngine;
using UnityEngine.EventSystems;

public enum HoldKind { Gas, Brake, Nitro, Spray }

/// Put on a UI Button/Image. While held, sets the matching InputHub flag.
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public HoldKind kind;

    void Set(bool v)
    {
        switch (kind)
        {
            case HoldKind.Gas: InputHub.Gas = v; break;
            case HoldKind.Brake: InputHub.Brake = v; break;
            case HoldKind.Nitro: InputHub.Nitro = v; break;
            case HoldKind.Spray: InputHub.Spray = v; break;
        }
    }

    public void OnPointerDown(PointerEventData e) { Set(true); }
    public void OnPointerUp(PointerEventData e) { Set(false); }
    public void OnPointerExit(PointerEventData e) { Set(false); }
    void OnDisable() { Set(false); }
}
