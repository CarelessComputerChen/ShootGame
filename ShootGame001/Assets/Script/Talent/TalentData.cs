using UnityEngine;
using System;

public enum TalentType
{
    AttackPowerUp,    // 攻击力提升
    AttackSpeedUp,    // 攻速提升
    MaxHPUp,          // 血量上限提升
    KnockbackUp,      // 击退强化
    BounceCountUp,    // 魔法球反弹次数
    MultiShot         // 多发弹道
}

[Serializable]
public class TalentConfig
{
    public TalentType talentType;
    public string talentName;
    public string talentDesc;
    public int costPerLevel;
    public int maxLevel;
    public int currentLevel;
    public float valuePerLevel;
}

public class TalentData : MonoBehaviour
{
    public static TalentData Instance;
    public TalentConfig[] allTalents;

    // 新增：防止效果重复应用的开关
    private bool _isEffectApplied = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadTalentData(); // 启动时加载存档等级
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public TalentConfig GetTalentConfig(TalentType type)
    {
        foreach (var talent in allTalents)
        {
            if (talent.talentType == type)
            {
                return talent;
            }
        }
        Debug.LogError($"未找到天赋配置：{type}");
        return null;
    }

    public bool UpgradeTalent(TalentType type)
    {
        TalentConfig talent = GetTalentConfig(type);
        if (talent == null) return false;

        if (talent.currentLevel >= talent.maxLevel)
        {
            Debug.LogWarning($"{talent.talentName}已达最大等级！");
            return false;
        }

        bool canSpend = GameManager.Instance.SpendTalentPoints(talent.costPerLevel);
        if (!canSpend)
        {
            Debug.LogWarning("天赋点不足！");
            return false;
        }

        talent.currentLevel++;
        Debug.Log($"{talent.talentName}升级至{talent.currentLevel}级！");

        ApplyTalentEffect(talent); // 升级后立即应用效果
        SaveTalentData(); // 升级后立即保存等级（核心：确保等级存到本地）
        return true;
    }

    // 核心修复：所有加成基于「初始值 + 等级×每级加成」计算，避免重复叠加
    public void ApplyTalentEffect(TalentConfig talent)
    {
        PlayerStats playerStats = FindObjectOfType<PlayerStats>();
        if (playerStats == null)
        {
            Debug.LogWarning("当前场景无Player，天赋效果将在Player生成后生效！");
            return;
        }

        switch (talent.talentType)
        {
            case TalentType.AttackPowerUp:
                // 初始攻击力10 + 等级×每级加成（比如每级+2）
                playerStats.attackPower = 10 + (int)(talent.currentLevel * talent.valuePerLevel);
                break;
            case TalentType.AttackSpeedUp:
                // 初始攻速1f - 等级×每级加成（比如每级-0.1），最低0.2f
                playerStats.attackSpeed = Mathf.Max(0.2f, 1f - (talent.currentLevel * talent.valuePerLevel));
                break;
            case TalentType.MaxHPUp:
                // 核心修复：初始血量100 + 等级×每级加成（比如每级+20），而非增量叠加
                int totalHPBonus = (int)(talent.currentLevel * talent.valuePerLevel);
                playerStats.maxHP = 100 + totalHPBonus;
                playerStats.currentHP = playerStats.maxHP; // 同步当前血量为满值
                playerStats.UpdateHPUI(); // 立即更新血条UI
                break;
            case TalentType.KnockbackUp:
                // 初始击退50 + 等级×每级加成（比如每级+10）
                playerStats.knockbackPower = 50 + (int)(talent.currentLevel * talent.valuePerLevel);
                break;
            case TalentType.BounceCountUp:
                PlayerAttack playerAttack = FindObjectOfType<PlayerAttack>();
                if (playerAttack != null && playerAttack.magicBallPrefab != null)
                {
                    MagicBall magicBall = playerAttack.magicBallPrefab.GetComponent<MagicBall>();
                    if (magicBall != null)
                    {
                        // 初始反弹3次 + 等级×每级加成（比如每级+1）
                        magicBall.maxBounceCount = 3 + (int)(talent.currentLevel * talent.valuePerLevel);
                    }
                }
                break;
            case TalentType.MultiShot:
                PlayerAttack pa = playerStats.GetComponent<PlayerAttack>();
                if (pa != null)
                {
                    // 多发等级直接等于天赋等级（0=1发，1=2发...）
                    pa.multiShotLevel = talent.currentLevel;
                }
                break;
        }
    }

    private void UpdateMagicBallBounceCount(TalentConfig talent)
    {
        PlayerAttack playerAttack = FindObjectOfType<PlayerAttack>();
        if (playerAttack == null || playerAttack.magicBallPrefab == null) return;

        MagicBall magicBallPrefabScript = playerAttack.magicBallPrefab.GetComponent<MagicBall>();
        if (magicBallPrefabScript != null)
        {
            magicBallPrefabScript.maxBounceCount = 3 + (int)(talent.currentLevel * talent.valuePerLevel);
        }
    }

    // 保存天赋等级到本地（PlayerPrefs），重启游戏不丢失
    public void SaveTalentData()
    {
        foreach (var talent in allTalents)
        {
            // 以「Talent_天赋类型_Level」为键，保存当前等级
            PlayerPrefs.SetInt($"Talent_{talent.talentType}_Level", talent.currentLevel);
        }
        PlayerPrefs.Save(); // 强制写入本地，确保保存成功
        Debug.Log("✅ 天赋等级已保存到本地！");
    }

    // 加载本地保存的天赋等级
    public void LoadTalentData()
    {
        foreach (var talent in allTalents)
        {
            string saveKey = $"Talent_{talent.talentType}_Level";
            if (PlayerPrefs.HasKey(saveKey))
            {
                // 读取本地保存的等级，恢复到内存中
                talent.currentLevel = PlayerPrefs.GetInt(saveKey);
                Debug.Log($"🔄 加载天赋{talent.talentName}等级：{talent.currentLevel}");
            }
            else
            {
                // 首次进入游戏，等级初始化为0
                talent.currentLevel = 0;
            }
        }
        // 延迟0.1秒应用效果（等Player生成后再执行）
        Invoke(nameof(ReApplyAllTalentEffects), 0.1f);
    }

    // 新增：仅应用一次所有天赋效果，避免重复叠加
    public void ReApplyAllTalentEffects()
    {
        if (_isEffectApplied) return; // 已应用过，直接返回

        foreach (var talent in allTalents)
        {
            ApplyTalentEffect(talent); // 基于加载的等级，重新计算所有加成
        }
        _isEffectApplied = true; // 标记为已应用，防止重复执行
        Debug.Log("✅ 所有天赋效果已加载并应用（仅执行一次）");
    }

    public string GetTalentTotalBonus(TalentType type)
    {
        TalentConfig talent = GetTalentConfig(type);
        if (talent == null) return "0";

        switch (type)
        {
            case TalentType.AttackPowerUp:
                return $"+{talent.currentLevel * talent.valuePerLevel}";
            case TalentType.AttackSpeedUp:
                return $"-{talent.currentLevel * talent.valuePerLevel}秒";
            case TalentType.MaxHPUp:
                return $"+{talent.currentLevel * talent.valuePerLevel}";
            case TalentType.KnockbackUp:
                return $"+{talent.currentLevel * talent.valuePerLevel}";
            case TalentType.BounceCountUp:
                return $"+{talent.currentLevel * talent.valuePerLevel}次";
            case TalentType.MultiShot:
                return $"{1 + talent.currentLevel}发";
            default:
                return "0";
        }
    }
}