using UnityEngine;
using UnityEngine.InputSystem;

public class mouseCursor : MonoBehaviour
{
    public float zOffset = -0.1f;
    void Start()
    {
        Cursor.visible = false;
    }

    void Update()
    {
        Vector2 cursorPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        transform.position = new Vector3(cursorPos.x, cursorPos.y, zOffset);
    }
}
