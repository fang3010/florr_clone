using UnityEngine;
using UnityEngine.InputSystem; // 多加這行，改用新版輸入系統

public class PlayerMove : MonoBehaviour
{
    public float smoothSpeed = 5f;

    void Update()
    {
        if (Mouse.current == null) return;

        // 新版讀取滑鼠位置的方式
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(screenPos);
        mousePos.z = 0f;

        transform.position = Vector3.Lerp(
            transform.position,
            mousePos,
            smoothSpeed * Time.deltaTime
        );
    }
}