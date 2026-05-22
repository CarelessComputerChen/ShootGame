using UnityEngine;

// 魔法球脚本
public class MagicBall : MonoBehaviour
{
    [Header("魔法球设置")]
    public int damage = 10; // 伤害（由PlayerAttack赋值）
    public int knockbackPower = 50; // 击退力度
    public int maxBounceCount = 3; // 最大反弹次数
    private int _currentBounceCount = 0;
    public float lifeTime = 5f; // 最大存活时间

    void Start()
    {
        // 超时自动销毁
        Destroy(gameObject, lifeTime);
    }

    // 碰撞检测
    private void OnCollisionEnter(Collision collision)
    {
        // 碰撞敌人（史莱姆）
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 调用敌人受击方法
            SlimeAI slime = collision.gameObject.GetComponent<SlimeAI>();
            if (slime != null)
            {
                slime.TakeDamage(damage, transform.forward);
            }

            // 销毁魔法球
            Destroy(gameObject);
            return;
        }

        // 碰撞墙体/地面（反弹）
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Ground"))
        {
            _currentBounceCount++;
            // 超过最大反弹次数销毁
            if (_currentBounceCount >= maxBounceCount)
            {
                Destroy(gameObject);
            }
        }

        // 碰撞玩家（无效果）
        if (collision.gameObject.CompareTag("Player"))
        {
            Physics.IgnoreCollision(collision.collider, GetComponent<Collider>());
        }
    }
}