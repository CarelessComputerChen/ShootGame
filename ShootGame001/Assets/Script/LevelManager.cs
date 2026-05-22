using UnityEngine;
using System.Collections;

// 4.1 关卡系统核心管理器
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("引用")]
    public EnemySpawner enemySpawner; // 你的敌人生成器
    public float clearDelay = 2f; // 清怪后延迟结算

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 启动关卡（普通/无尽通用）
    public void StartLevel(int level)
    {
        if (GameManager.Instance.isEndlessMode)
        {
            StartEndlessWave(GameManager.Instance.endlessWave);
            return;
        }

        // 普通关卡：按文档生成敌人属性
        int enemyCount = GetEnemyCountByLevel(level);
        int hp = GetEnemyHpByLevel(level);
        int damage = GetEnemyDamageByLevel(level);
        float speed = GetEnemySpeedByLevel(level);
        int gold = GetEnemyGoldByLevel(level);

        enemySpawner.SpawnEnemiesByLevel(enemyCount, hp, damage, speed, gold);
        LevelUIManager.Instance.UpdateLevelText(level);
        Debug.Log($"🎮 开始第{level}关，敌人：{enemyCount}个");
    }

    // 无尽模式波次
    public void StartEndlessWave(int wave)
    {
        int count = 5 + wave * 2;
        int hp = 30 + wave * 10;
        int damage = 10 + wave * 5;
        float speed = 2f + wave * 0.2f;
        int gold = 10 + wave * 5;

        enemySpawner.SpawnEnemiesByLevel(count, hp, damage, speed, gold);
        LevelUIManager.Instance.UpdateLevelText(wave);
        Debug.Log($"🔄 无尽第{wave}波，敌人：{count}个");
    }

    // 敌人死亡调用，判断是否清场
    public void OnEnemyDead()
    {
        if (GameManager.Instance.isLevelCleared) return;

        int alive = GameObject.FindGameObjectsWithTag("Enemy").Length;
        LevelUIManager.Instance.UpdateRemainingEnemiesText(alive);

        if (alive <= 0)
        {
            StartCoroutine(OnClearCoroutine());
        }
    }

    // 清场延迟结算
    IEnumerator OnClearCoroutine()
    {
        yield return new WaitForSeconds(clearDelay);

        if (GameManager.Instance.isEndlessMode)
        {
            // 无尽：下一波
            GameManager.Instance.endlessWave++;
            GameManager.Instance.SaveGameData();
            StartEndlessWave(GameManager.Instance.endlessWave);
        }
        else
        {
            // 普通：通关
            GameManager.Instance.OnLevelClear();
        }



    }

    // 文档数值规则 ↓↓↓========================================
    private int GetEnemyCountByLevel(int lv) => lv == 1 ? 5 : (lv == 2 ? 8 : 8 + (lv - 2) * 3);
    private int GetEnemyHpByLevel(int lv) => lv == 1 ? 30 : (lv == 2 ? 40 : 40 + (lv - 2) * 10);
    private int GetEnemyDamageByLevel(int lv) => lv == 1 ? 10 : (lv == 2 ? 15 : 15 + (lv - 2) * 5);
    private float GetEnemySpeedByLevel(int lv) => lv == 1 ? 2f : (lv == 2 ? 2.5f : 2.5f + (lv - 2) * 0.3f);
    private int GetEnemyGoldByLevel(int lv) => lv == 1 ? 10 : (lv == 2 ? 15 : 15 + (lv - 2) * 5);
}