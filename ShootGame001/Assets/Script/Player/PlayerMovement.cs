using UnityEngine;

// 最终版：解决偶尔跳不了 + 鼠标移动即控视角
public class PlayerFinalControl : MonoBehaviour
{
    [Header("基础设置")]
    public float moveSpeed = 3f;
    public float mouseSensitivity = 2f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("跳跃容错（解决偶尔跳不了）")]
    public float groundCheckOffset = 0.1f; // 接地检测偏移（向下多检测一点）
    public float groundBufferTime = 0.1f; // 接地缓冲（落地后0.1秒内仍能跳）
    private float _groundBufferTimer;     // 缓冲计时器

    private CharacterController _controller;
    private Camera _playerCamera;
    private float _xRotation = 0f;
    private Vector3 _velocity;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _playerCamera = GetComponentInChildren<Camera>();

        if (_controller == null)
        {
            Debug.LogError("❌ 请给Player添加CharacterController组件！");
            enabled = false;
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. 优化后的接地检测（带缓冲）
        CheckGroundedWithBuffer();

        // 2. 鼠标视角（无右键限制）
        MouseLook();

        // 3. 移动
        Move();

        // 4. 跳跃（带缓冲容错）
        Jump();

        // 5. 重力
        ApplyGravity();
    }

    // ===== 核心优化：带缓冲的接地检测 =====
    private void CheckGroundedWithBuffer()
    {
        // 方式1：原生isGrounded + 向下偏移（扩大检测范围）
        bool isActuallyGrounded = _controller.isGrounded;

        // 方式2：额外射线检测（双重保险，避免原生检测漏判）
        Vector3 rayOrigin = transform.position + Vector3.down * groundCheckOffset;
        bool rayCheckGrounded = Physics.Raycast(rayOrigin, Vector3.down, 0.2f);

        // 只要其中一个检测到接地，就重置缓冲计时器
        if (isActuallyGrounded || rayCheckGrounded)
        {
            _groundBufferTimer = groundBufferTime;
            Debug.DrawRay(rayOrigin, Vector3.down * 0.2f, Color.green); // 绿色=接地
        }
        else
        {
            _groundBufferTimer -= Time.deltaTime;
            Debug.DrawRay(rayOrigin, Vector3.down * 0.2f, Color.red);   // 红色=浮空
        }

        // 调试日志（按空格时看，知道为啥跳不了）
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log($"📌 按空格时：原生接地={isActuallyGrounded} | 射线接地={rayCheckGrounded} | 缓冲剩余={_groundBufferTimer:F2}");
        }
    }

    // ===== 优化后的跳跃（缓冲时间内都能跳）=====
    private void Jump()
    {
        // 只要缓冲计时器>0，就判定“可跳”（哪怕瞬间浮空）
        if (Input.GetKeyDown(KeyCode.Space) && _groundBufferTimer > 0)
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            _groundBufferTimer = 0; // 跳完立即清零，避免二段跳
            Debug.Log("✅ 跳跃成功触发！");
        }
    }

    // 以下逻辑和之前一致，无需改
    private void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 moveDir = (transform.right * h + transform.forward * v).normalized;
        _controller.Move(moveDir * moveSpeed * Time.deltaTime);
    }

    private void MouseLook()
    {
        if (_playerCamera == null) return;

        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity * Time.deltaTime;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -80f, 80f);
        _playerCamera.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    private void ApplyGravity()
    {
        if (_controller.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }
        _velocity.y += gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);
    }

    void OnApplicationFocus(bool hasFocus)
    {
        Cursor.lockState = hasFocus ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !hasFocus;
    }
}