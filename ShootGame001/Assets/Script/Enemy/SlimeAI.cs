using UnityEngine;
using UnityEngine.AI;

// 史莱姆AI脚本（修复空引用+子物体残留+动画卡顿问题 最终版）
public class SlimeAI : MonoBehaviour
{
    [Header("史莱姆属性（第一关参数）")]
    public int hp = 30;
    public int damage = 10;
    public float moveSpeed = 2f;
    public int goldReward = 10;

    private NavMeshAgent _agent;
    private Transform _playerTransform;
    private bool _isDead = false;
    private Rigidbody _rb;
    private Animator _anim;

    private float _attackCooldown = 1f;
    private float _attackCooldownTimer = 0f;

    void Start()
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        _agent = GetComponent<NavMeshAgent>();
        _rb = GetComponent<Rigidbody>();
        _anim = GetComponentInChildren<Animator>();

        // 空引用检查
        if (_agent == null)
        {
            Debug.LogError("史莱姆缺少NavMeshAgent组件！", this);
            return;
        }
        if (!_agent.enabled) _agent.enabled = true;

        if (_rb == null)
        {
            Debug.LogError("史莱姆缺少Rigidbody组件！", this);
            return;
        }

        _agent.speed = moveSpeed;
        _rb.isKinematic = false;
        _rb.freezeRotation = true;

        if (_playerTransform != null && _agent.enabled)
        {
            _agent.SetDestination(_playerTransform.position);
        }

        _attackCooldownTimer = 0f;
    }

    void Update()
    {
        // 🔥 死亡直接跳过所有逻辑，彻底杜绝空引用！
        if (_isDead) return;

        if (_attackCooldownTimer > 0)
            _attackCooldownTimer -= Time.deltaTime;

        if (_playerTransform != null)
        {
            if (!_agent.enabled && !IsInvoking("ResumeMovement"))
                _agent.enabled = true;

            if (_agent.isActiveAndEnabled)
                _agent.SetDestination(_playerTransform.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isDead || _attackCooldownTimer > 0 || !other.CompareTag("Player"))
            return;

        // 🔥 加空引用检查，杜绝报错！
        PlayerStats playerStats = other.GetComponent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.TakeDamage(damage);
            _attackCooldownTimer = _attackCooldown;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (_isDead || _attackCooldownTimer > 0 || !other.CompareTag("Player"))
            return;

        PlayerStats playerStats = other.GetComponent<PlayerStats>();
        if (playerStats != null)
        {
            AttackAnimation();
            playerStats.TakeDamage(damage);
            _attackCooldownTimer = _attackCooldown;
        }
    }
    private void AttackAnimation()
    {
        _anim.SetTrigger("Attack");  // 触发攻击动画

    }


    public void TakeDamage(int damage, Vector3 knockbackDir)
    {
        if (_isDead) return;

        hp -= damage;
        Debug.Log($"史莱姆剩余血量：{hp}");

        if (_agent.enabled)
        {
            _agent.enabled = false;
            _rb.isKinematic = false;
            _rb.AddForce(knockbackDir * 50, ForceMode.Impulse);
            Invoke("ResumeMovement", 0.2f);
        }

        if (hp <= 0)
        {
            Die();
        }
    }

    private void ResumeMovement()
    {
        if (_rb == null || _agent == null) return;

        _rb.isKinematic = false;
        _rb.freezeRotation = true;
        _agent.enabled = true;
    }

    // 🔥 最终修复版 Die()：彻底解决空引用+子物体残留+动画问题
    private void Die()
    {
        // 1. 先标记死亡，禁止所有后续逻辑
        if (_isDead) return; // 防止重复调用
        _isDead = true;
        Debug.Log("史莱姆被击败！获得金币：" + goldReward);

        // 2. 立刻停止所有协程/延迟调用，杜绝空引用
        StopAllCoroutines();
        CancelInvoke();

        // 3. 强制停止子物体动画（立刻停，不卡）
        Animator[] allAnimators = GetComponentsInChildren<Animator>(true);
        foreach (Animator anim in allAnimators)
        {
            if (anim != null)
            {
                anim.enabled = false;
                anim.StopPlayback();
            }
        }

        // 4. 关闭导航，防止空引用
        if (_agent != null)
        {
            _agent.isStopped = true;
            _agent.enabled = false;
        }

        // 5. 奖励逻辑（加空引用检查，彻底杜绝报错！）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddGold(goldReward);
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnEnemyDead();
        }

        // 6. 🔥 核心：销毁整个父物体+所有子物体，一了百了
        Destroy(gameObject);
    }
}