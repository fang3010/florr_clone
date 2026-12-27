using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // 要跟隨的目標（就是你的圓圈）
    public float smoothSpeed = 5f; // 攝影機跟上的平滑速度

    // LateUpdate 會在所有 Update（角色移動）算完之後才執行，畫面比較不會抖
    void LateUpdate()
    {
        if (target == null) return;

        // 目標位置：X、Y 跟著圓圈，Z 軸一定要保持 -10（2D 攝影機的距離）
        Vector3 desiredPos = new Vector3(target.position.x, target.position.y, -10f);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            smoothSpeed * Time.deltaTime
        );
    }
}