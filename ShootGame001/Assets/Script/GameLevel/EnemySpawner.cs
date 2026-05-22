using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Header("生成设置")]
    public GameObject slimePrefab;       // 拖入史莱姆预制体
    public float spawnRadius = 10f;      // 围绕玩家多大范围生成
    public int spawnCount = 5;           // 直接在Unity里调生成数量！！！

    [Header("敌人属性")]
    public int enemyHP = 100;
    public int enemyDamage = 10;
    public float enemySpeed = 3.5f;
    public int enemyGold = 5;

    private Transform _player;

    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        SpawnEnemies(); // 游戏开始自动生成
    }

    // 生成敌人（围绕玩家）
    public void SpawnEnemies()
    {
        if (slimePrefab == null || _player == null)
        {
            Debug.LogError("Slime Prefab 或 Player 未设置！");
            return;
        }

        for (int i = 0; i < spawnCount; i++)
        {
            // 围绕玩家随机位置
            Vector3 randomDir = Random.insideUnitSphere.normalized;
            randomDir.y = 0;
            Vector3 spawnPos = _player.position + randomDir * Random.Range(3f, spawnRadius);

            // 确保在可行走区域
            if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                GameObject slime = Instantiate(slimePrefab, hit.position, Quaternion.identity);

                SlimeAI ai = slime.GetComponent<SlimeAI>();
                if (ai != null)
                {
                    ai.hp = enemyHP;
                    ai.damage = enemyDamage;
                    ai.moveSpeed = enemySpeed;
                    ai.goldReward = enemyGold;
                }

                NavMeshAgent agent = slime.GetComponent<NavMeshAgent>();
                if (agent != null)
                {
                    agent.speed = enemySpeed;
                }
            }
        }

        if (LevelUIManager.Instance != null)
            LevelUIManager.Instance.UpdateRemainingEnemiesText(spawnCount);
    }

    // 给外部按钮/关卡调用（保留原功能）
    public void SpawnEnemiesByLevel(int count, int hp, int damage, float speed, int gold)
    {
        spawnCount = count;
        enemyHP = hp;
        enemyDamage = damage;
        enemySpeed = speed;
        enemyGold = gold;

        SpawnEnemies();
    }
}