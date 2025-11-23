using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [SerializeField] Texture2D cursorNomal;
    [SerializeField] Texture2D cursorShoot;
    [SerializeField] Texture2D cursorReLoad;
    Vector2 hotspot = new Vector2(16, 48);
    void Start()
    {
        Cursor.SetCursor(cursorNomal, hotspot, CursorMode.Auto);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.SetCursor(cursorShoot, hotspot, CursorMode.Auto);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            Cursor.SetCursor(cursorNomal, hotspot, CursorMode.Auto);
        }

        if (Input.GetMouseButtonDown(1))
        {
            Cursor.SetCursor(cursorReLoad, hotspot, CursorMode.Auto);
        }
        else if (Input.GetMouseButtonUp(1))
        {
            Cursor.SetCursor(cursorNomal, hotspot, CursorMode.Auto);
        }
    }
}
