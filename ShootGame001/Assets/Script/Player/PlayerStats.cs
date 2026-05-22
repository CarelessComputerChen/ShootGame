using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    [Header("基础属性")]
    public int maxHP = 100;
    public int currentHP;
    public int attackPower = 10;
    public float attackSpeed = 1f;
    public int knockbackPower = 50;
    private int _initialMaxHP; // 初始血量标记

    [Header("受击设置")]
    public float invincibilityTime = 0.5f;
    private bool _isInvincible = false;
    private float _invincibilityTimer = 0f;
    public float damageCooldown = 1f;
    private float _damageCooldownTimer = 0f;

    [Header("UI引用")]
    public Slider hpSlider;
    public TextMeshProUGUI hpText;


    void Start()
    {
        _initialMaxHP = 100; // 固定初始血量为100
        maxHP = _initialMaxHP; // 初始化maxHP为初始值
        currentHP = maxHP;
        _damageCooldownTimer = 0f;
        UpdateHPUI();

        // Player生成后，主动触发天赋效果加载（兜底保障）
        if (TalentData.Instance != null)
        {
            TalentData.Instance.ReApplyAllTalentEffects();
        }
    }

    void Update()
    {
        if (_isInvincible)
        {
            _invincibilityTimer -= Time.deltaTime;
            if (_invincibilityTimer <= 0)
            {
                _isInvincible = false;
            }
        }

        if (_damageCooldownTimer > 0)
        {
            _damageCooldownTimer -= Time.deltaTime;
        }
    }

    public void TakeDamage(int damage)
    {
        if (_isInvincible || _damageCooldownTimer > 0) return;

        currentHP = Mathf.Max(0, currentHP - damage);
        Debug.Log($"🩸 玩家受击！掉血{damage}，当前血量：{currentHP}/{maxHP}");
        UpdateHPUI();

        _isInvincible = true;
        _invincibilityTimer = invincibilityTime;
        _damageCooldownTimer = damageCooldown;

        if (currentHP <= 0)
        {
            Die();
        }
    }

    public void Heal(int healAmount)
    {
        currentHP = Mathf.Min(maxHP, currentHP + healAmount);
        Debug.Log($"❤️ 玩家回血{healAmount}，当前血量：{currentHP}/{maxHP}");
        UpdateHPUI();
    }

    // 【删除】增量叠加的UpgradeMaxHP方法（核心：避免重复加血量）
    // 改为在TalentData的ApplyTalentEffect中直接计算maxHP

    public void UpgradeAttackPower(int amount)
    {
        attackPower += amount;
        Debug.Log($"⚔️ 攻击力提升{amount}，当前攻击力：{attackPower}");
    }

    public void UpgradeAttackSpeed(float amount)
    {
        attackSpeed = Mathf.Max(0.2f, attackSpeed - amount);
        Debug.Log($"⚡ 攻速提升，当前攻速：{attackSpeed}秒/发");
    }

    private void Die()
    {
        Debug.Log("💀 玩家死亡！");
        Time.timeScale = 0f;
        // SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        GameRetry gameRetry = FindObjectOfType<GameRetry>();
        if (gameRetry != null)
            gameRetry.TriggerGameOver();
    }

    public void UpdateHPUI()
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
        else
        {
            Debug.LogWarning("⚠️ 未绑定血量Slider！");
        }

        if (hpText != null)
        {
            hpText.text = $"{currentHP}/{maxHP}";
        }
        else
        {
            Debug.LogWarning("⚠️ 未绑定血量TextMeshPro！");
        }
    }
}