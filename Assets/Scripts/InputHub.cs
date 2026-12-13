using UnityEngine;

/// Single place all input flows through. Mobile UI writes to it, keyboard is added on top for testing in the Editor.
public static class InputHub
{
    public static Vector2 Move;      // virtual joystick
    public static Vector2 Look;      // accumulated look-pad drag (pixels)
    public static bool Gas, Brake, Nitro, Spray;

    public static Vector2 Axis()
    {
        Vector2 v = Move;
#if ENABLE_LEGACY_INPUT_MANAGER
        v += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        return Vector2.ClampMagnitude(v, 1f);
    }

    public static Vector2 ConsumeLook() { var v = Look; Look = Vector2.zero; return v; }

    public static bool Key(KeyCode k)
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKey(k);
#else
        return false;
#endif
    }

    public static bool KeyDown(KeyCode k)
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(k);
#else
        return false;
#endif
    }
}
