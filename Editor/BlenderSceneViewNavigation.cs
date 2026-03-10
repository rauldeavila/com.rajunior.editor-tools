using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class BlenderSceneViewNavigation
{
    private static bool isOrbiting;
    private static bool isPanning;
    private static Vector2 lastMousePosition;

    private const float OrbitSpeed = 0.2f;
    private const float PanSpeed = 0.0035f;
    private const float ZoomSpeed = 0.08f;

    static BlenderSceneViewNavigation()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private static void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;
        if (e == null) return;

        HandleOrbitAndPan(sceneView, e);
        HandleZoom(sceneView, e);
    }

    private static void HandleOrbitAndPan(SceneView sceneView, Event e)
    {
        if (e.type == EventType.MouseDown && e.button == 2)
        {
            lastMousePosition = e.mousePosition;

            if (e.shift)
                isPanning = true;
            else
                isOrbiting = true;

            e.Use();
        }

        if (e.type == EventType.MouseDrag && e.button == 2)
        {
            Vector2 delta = e.mousePosition - lastMousePosition;
            lastMousePosition = e.mousePosition;

            if (isOrbiting)
            {
                Orbit(sceneView, delta);
                e.Use();
            }
            else if (isPanning)
            {
                Pan(sceneView, delta);
                e.Use();
            }
        }

        if (e.type == EventType.MouseUp && e.button == 2)
        {
            isOrbiting = false;
            isPanning = false;
            e.Use();
        }
    }

    private static void HandleZoom(SceneView sceneView, Event e)
    {
        if (e.type != EventType.ScrollWheel) return;

        Zoom(sceneView, e.delta.y);
        e.Use();
    }

    private static void Orbit(SceneView sceneView, Vector2 delta)
    {
        Quaternion rotation = sceneView.rotation;

        float yaw = delta.x * OrbitSpeed;
        float pitch = delta.y * OrbitSpeed; // invertido aqui

        rotation = Quaternion.AngleAxis(yaw, Vector3.up) * rotation;
        rotation = rotation * Quaternion.AngleAxis(pitch, Vector3.right);

        sceneView.rotation = rotation;
        sceneView.Repaint();
    }

    private static void Pan(SceneView sceneView, Vector2 delta)
    {
        Camera cam = sceneView.camera;
        if (cam == null) return;

        Vector3 right = cam.transform.right;
        Vector3 up = cam.transform.up;

        float distanceFactor = Mathf.Max(sceneView.size, 0.01f);

        Vector3 movement =
            (-right * delta.x + up * delta.y) * PanSpeed * distanceFactor; // invertido aqui

        sceneView.pivot += movement;
        sceneView.Repaint();
    }

    private static void Zoom(SceneView sceneView, float scrollDelta)
    {
        float zoomAmount = scrollDelta * ZoomSpeed * Mathf.Max(sceneView.size, 0.01f);

        sceneView.size = Mathf.Max(0.01f, sceneView.size + zoomAmount);
        sceneView.Repaint();
    }
}
