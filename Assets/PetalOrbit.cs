using UnityEngine;
using UnityEngine.InputSystem;

public class PetalOrbit : MonoBehaviour
{
    public float rotateSpeed = 120f;   // 旋轉速度
    public float normalRadius = 1.5f;  // 預設半徑
    public float attackRadius = 2.6f;  // 按住左鍵：張開半徑
    public float defendRadius = 0.9f;  // 按住右鍵：縮回半徑
    public float radiusSpeed = 8f;     // 張開／縮回的平滑速度

    void Update()
    {
        // 1. 讓轉盤繼續旋轉
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);

        // 2. 根據滑鼠按鍵決定目標半徑
        float targetRadius = normalRadius;
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.isPressed)
                targetRadius = attackRadius;
            else if (Mouse.current.rightButton.isPressed)
                targetRadius = defendRadius;
        }

        // 3. 把每片花瓣平滑移到目標半徑上（保持原本的方向不變）
        foreach (Transform petal in transform)
        {
            Vector3 dir = petal.localPosition.normalized;
            Vector3 targetPos = dir * targetRadius;
            petal.localPosition = Vector3.Lerp(
                petal.localPosition,
                targetPos,
                radiusSpeed * Time.deltaTime
            );
        }
    }
}