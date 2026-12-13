using UnityEngine;

/// Orthographic camera looking straight down, rendering to a RenderTexture shown in a round UI RawImage.
[RequireComponent(typeof(Camera))]
public class MinimapCamera : MonoBehaviour
{
    public float height = 150f;
    public bool rotateWithMainCamera = true;

    void LateUpdate()
    {
        if (MissionManager.I == null) return;
        Transform t = MissionManager.I.Active;
        transform.position = t.position + Vector3.up * height;
        float yaw = rotateWithMainCamera && Camera.main ? Camera.main.transform.eulerAngles.y : 0f;
        transform.rotation = Quaternion.Euler(90f, yaw, 0f);
    }
}
