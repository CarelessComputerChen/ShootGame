using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class EditorResetData : MonoBehaviour
{
    [Header("初始值配置")]
    public int initialGold = 0;
    public int initialTalentPoints = 2;
    public int initialMaxHP = 100;
    public int initialAttackPower = 10;
    public float initialAttackSpeed = 1f;
    public int initialKnockback = 50;
    public int initialBounceCount = 3;

    // 【仅保留】右键手动重置入口（核心！）
    [ContextMenu("🔥 手动重置所有数据到初始状态")]
    public void ResetAllDataToInitial()
    {
        ClearAllPlayerPrefs();
        ResetTalentDataToZero();
        ResetGameManagerValues();
        ResetPlayerStats();
        ResetPlayerAttackAndMagicBall();
        MarkDataAsDirty();
        Debug.Log("✅ 手动重置完成！仅在右键点击时执行");
    }

    // ========== 移除所有 Awake/Start/Update 方法，避免自动执行 ==========
    // 彻底删除这三个方法，让脚本永远不会自动运行

    // 其他重置逻辑保留（ClearAllPlayerPrefs/ResetTalentDataToZero等）
    private void ClearAllPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    private void ResetTalentDataToZero()
    {
        TalentData talentData = FindObjectOfType<TalentData>();
        if (talentData != null)
        {
            foreach (var talent in talentData.allTalents)
            {
                talent.currentLevel = 0;
            }
            talentData.SaveTalentData();
        }
    }

    private void ResetGameManagerValues()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.currentGold = initialGold;
            gameManager.currentTalentPoints = initialTalentPoints;
            gameManager.SaveGameData();
        }
    }

    private void ResetPlayerStats()
    {
        PlayerStats playerStats = FindObjectOfType<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.maxHP = initialMaxHP;
            playerStats.currentHP = initialMaxHP;
            playerStats.attackPower = initialAttackPower;
            playerStats.attackSpeed = initialAttackSpeed;
            playerStats.knockbackPower = initialKnockback;
            playerStats.UpdateHPUI();
        }
    }

    private void ResetPlayerAttackAndMagicBall()
    {
        PlayerAttack playerAttack = FindObjectOfType<PlayerAttack>();
        if (playerAttack != null)
        {
            playerAttack.multiShotLevel = 0;
            if (playerAttack.magicBallPrefab != null)
            {
                MagicBall magicBall = playerAttack.magicBallPrefab.GetComponent<MagicBall>();
                if (magicBall != null)
                {
                    magicBall.maxBounceCount = initialBounceCount;
                }
            }
        }
    }

    private void MarkDataAsDirty()
    {
        TalentData talentData = FindObjectOfType<TalentData>();
        GameManager gameManager = FindObjectOfType<GameManager>();
        PlayerStats playerStats = FindObjectOfType<PlayerStats>();
        PlayerAttack playerAttack = FindObjectOfType<PlayerAttack>();

        if (talentData != null) EditorUtility.SetDirty(talentData);
        if (gameManager != null) EditorUtility.SetDirty(gameManager);
        if (playerStats != null) EditorUtility.SetDirty(playerStats);
        if (playerAttack != null) EditorUtility.SetDirty(playerAttack);

        EditorApplication.RepaintHierarchyWindow();
        EditorApplication.RepaintProjectWindow();
    }
}