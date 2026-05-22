using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform target;        // 玩家
    public Vector3 offset = new Vector3(0, 10, 0); // 摄像机相对于玩家的偏移（俯视时通常只偏移 Y 轴）

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
            // 如果需要摄像机始终朝下，可以在 Inspector 中固定旋转，这里不做额外处理
        }
    }
}