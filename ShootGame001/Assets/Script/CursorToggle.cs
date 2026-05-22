using UnityEngine;

public class CursorToggle : MonoBehaviour
{
    [Header("按键设置")]
    [Tooltip("用于切换光标显示的鼠标按键")]
    public KeyCode toggleKey = KeyCode.Mouse1; // Mouse1 = 鼠标右键

    [Header("光标状态")]
    [Tooltip("初始时光标是否可见并解锁")]
    public bool startVisible = true;

    private bool isCursorVisible;

    void Start()
    {
        // 设置初始状态
        isCursorVisible = startVisible;
        ApplyCursorState();
    }

    void Update()
    {
        // 检测右键按下（GetKeyDown 只在按下瞬间触发一次）
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleCursor();
        }
    }

    private void ToggleCursor()
    {
        isCursorVisible = !isCursorVisible;
        ApplyCursorState();
    }

    private void ApplyCursorState()
    {
        if (isCursorVisible)
        {
            Cursor.lockState = CursorLockMode.None; // 光标自由移动
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked; // 光标锁定在屏幕中央
            Cursor.visible = false;
        }
    }

    // 可选：供外部脚本强制设置光标状态
    public void SetCursorVisible(bool visible)
    {
        isCursorVisible = visible;
        ApplyCursorState();
    }
}