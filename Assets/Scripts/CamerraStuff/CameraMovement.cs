using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Camera cam;
    private Vector3 dragOrigin;
    [SerializeField] private SpriteRenderer background;

    private void Update()
    {
        FollowCamera();
        ClampCamera();
    }


    private void FollowCamera() 
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            dragOrigin = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        }
        
        if (Mouse.current.leftButton.isPressed)
        {
            Vector3 difference = dragOrigin - cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            cam.transform.position += difference;
        }
    }

    void ClampCamera()
    {
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        Bounds bgBounds = background.bounds;

        float minX = bgBounds.min.x + camWidth;
        float maxX = bgBounds.max.x - camWidth;
        float minY = bgBounds.min.y + camHeight;
        float maxY = bgBounds.max.y - camHeight;

        Vector3 camPos = cam.transform.position;

        camPos.x = Mathf.Clamp(camPos.x, minX, maxX);
        camPos.y = Mathf.Clamp(camPos.y, minY, maxY);

        cam.transform.position = camPos;
    }





}
