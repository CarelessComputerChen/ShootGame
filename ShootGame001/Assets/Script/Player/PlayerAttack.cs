using UnityEngine;

// 主角攻击脚本（修复：子弹完全跟随准星上下/左右发射 + 新增多发弹道天赋）
public class PlayerAttack : MonoBehaviour
{
    [Header("攻击设置")]
    public Transform magicSpawnPoint; // 魔法球生成点（法杖位置）
    public GameObject magicBallPrefab; // 魔法球预制体
    public float magicBallSpeed = 20f; // 魔法球飞行速度

    [Header("多发弹道配置（天赋解锁）")]
    public int multiShotLevel = 0; // 0=单发，1=双发，2=三发
    public float multiShotAngle = 10f; // 多发扇形角度

    private Camera _playerCamera; // 玩家摄像机（准星对应的摄像机）
    private PlayerStats _playerStats;
    private float _attackCooldownTimer = 0f;

    void Start()
    {
        _playerStats = GetComponent<PlayerStats>();
        // 找到Player下的摄像机（确保是第一人称视角的摄像机）
        _playerCamera = GetComponentInChildren<Camera>();

        if (_playerCamera == null)
        {
            Debug.LogError("未找到玩家摄像机！请检查Player下是否有PlayerCamera对象");
        }
        if (magicSpawnPoint == null)
        {
            Debug.LogError("未设置魔法球发射点！请将MagicSpawnPoint拖入Inspector");
        }
    }

    void Update()
    {
        // 冷却计时
        if (_attackCooldownTimer > 0)
        {
            _attackCooldownTimer -= Time.deltaTime;
        }

        // 鼠标左键发射（冷却完成+摄像机存在）
        if (Input.GetMouseButtonDown(0) && _attackCooldownTimer <= 0 && _playerCamera != null)
        {
            ShootMagicBall();
            _attackCooldownTimer = _playerStats.attackSpeed;
        }
    }

    // 核心：子弹沿准星（屏幕中心）的实时方向发射 + 适配多发弹道天赋
    private void ShootMagicBall()
    {
        if (magicBallPrefab == null)
        {
            Debug.LogError("魔法球预制体未赋值！");
            return;
        }

        // 1. 从屏幕中心（准星位置）发射射线 → 获取准星的实时瞄准方向
        Ray ray = _playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        Vector3 shootDirection = ray.direction; // 保留Y轴，允许上下发射
        shootDirection.Normalize(); // 标准化方向，确保速度一致

        // 2. 根据多发等级发射对应数量的魔法球（天赋核心逻辑）
        int shotCount = 1 + multiShotLevel; // 0级=1发，1级=2发，2级=3发
        for (int i = 0; i < shotCount; i++)
        {
            // 计算扇形偏移角度（多发时左右分散）
            Vector3 currentDir = shootDirection;
            if (shotCount > 1)
            {
                // 双发：左右各偏移；三发：中+左+右
                float angleOffset = (i - (shotCount - 1) / 2f) * multiShotAngle;
                currentDir = Quaternion.Euler(0, angleOffset/3, 0) * shootDirection;
            }

            // 3. 从法杖位置生成魔法球
            GameObject magicBall = Instantiate(
                magicBallPrefab,
                magicSpawnPoint.position,
                Quaternion.LookRotation(currentDir) // 让魔法球朝向发射方向（视觉对齐）
            );

            // 4. 给魔法球添加准星方向的力
            Rigidbody rb = magicBall.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // 清除原有速度，避免叠加导致方向偏移
                rb.velocity = Vector3.zero;
                // 施加准星方向的力
                rb.AddForce(currentDir * magicBallSpeed, ForceMode.Impulse);
            }
            else
            {
                Debug.LogError("魔法球预制体缺少Rigidbody组件！");
            }

            // 5. 赋值攻击力/击退力（原有逻辑保留）
            MagicBall magicBallScript = magicBall.GetComponent<MagicBall>();
            if (magicBallScript != null)
            {
                magicBallScript.damage = _playerStats.attackPower;
                magicBallScript.knockbackPower = _playerStats.knockbackPower;
            }
        }
    }
}