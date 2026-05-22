using UnityEngine;
using System.Collections.Generic;

// 背包管理器（全局唯一，数据持久化）
public class BackpackManager : MonoBehaviour
{
    public static BackpackManager Instance;

    [Header("背包配置")]
    public int gridCount = 10;          // 10格背包
    public List<Item> items = new List<Item>();

    private PlayerStats _player;
    private PlayerAttack _playerAttack;

    private void Awake()
    {
        // 单例
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        // 初始化空背包
        InitEmptyBackpack();
        // 加载存档
        LoadBackpackData();
    }

    private void Start()
    {
        _player = FindObjectOfType<PlayerStats>();
        _playerAttack = FindObjectOfType<PlayerAttack>();
    }

    // 初始化10格空背包
    void InitEmptyBackpack()
    {
        items.Clear();
        for (int i = 0; i < gridCount; i++)
        {
            items.Add(null); // 空格子
        }
    }

    // ============= 道具添加（商店购买调用）=============
    public bool AddItem(Item newItem)
    {
        // 可堆叠：找同类叠加
        if (newItem.canStack)
        {
            foreach (var item in items)
            {
                if (item != null && item.itemType == newItem.itemType)
                {
                    item.count = Mathf.Min(item.count + newItem.count, item.maxStack);
                    SaveBackpackData();
                    return true;
                }
            }
        }
        // 不可堆叠/无同类：找空格子
        for (int i = 0; i < gridCount; i++)
        {
            if (items[i] == null)
            {
                items[i] = new Item();
                items[i].itemType = newItem.itemType;
                items[i].itemName = newItem.itemName;
                items[i].count = newItem.count;
                items[i].canStack = newItem.canStack;
                items[i].maxStack = newItem.maxStack;
                items[i].icon = newItem.icon;
                SaveBackpackData();
                return true;
            }
        }
        Debug.Log("背包已满！");
        return false;
    }

    // ============= 使用道具（药品/法杖）=============
    public void UseItem(int index)
    {
        if (index < 0 || index >= gridCount || items[index] == null) return;
        Item item = items[index];

        switch (item.itemType)
        {
            // 药品：回血
            case ItemType.Medicine_Lv1:
                _player.Heal(20);
                RemoveItem(index, 1);
                break;
            case ItemType.Medicine_Lv2:
                _player.Heal(50);
                RemoveItem(index, 1);
                break;
            case ItemType.Medicine_Lv3:
                _player.Heal(100);
                RemoveItem(index, 1);
                break;

            // 法杖：装备
            case ItemType.Staff_Lv2:
                EquipStaff(2);
                Debug.Log("装备2级法杖：双发+攻击+5+攻速-0.2");
                break;
            case ItemType.Staff_Lv3:
                EquipStaff(3);
                Debug.Log("装备3级法杖：三发+攻击+10+攻速-0.4");
                break;

            // 天赋点：直接增加
            case ItemType.TalentPoint:
                GameManager.Instance.AddTalentPoints(1);
                RemoveItem(index, 1);
                break;
        }
    }

    // 装备法杖（对接你的现有属性）
    void EquipStaff(int lv)
    {
        if (lv == 2)
        {
            _player.UpgradeAttackPower(5);
            _player.UpgradeAttackSpeed(0.2f);
            _playerAttack.multiShotLevel = 1; // 双发
        }
        if (lv == 3)
        {
            _player.UpgradeAttackPower(10);
            _player.UpgradeAttackSpeed(0.4f);
            _playerAttack.multiShotLevel = 2; // 三发
        }
    }

    // 移除道具
    void RemoveItem(int index, int count)
    {
        items[index].count -= count;
        if (items[index].count <= 0) items[index] = null;
        SaveBackpackData();
        // 刷新UI
        BackpackUI.Instance.RefreshUI();
    }

    // ============= 快捷栏（数字键1/2/3）=============
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) UseItem(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) UseItem(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) UseItem(2);
    }

    // ============= 数据持久化 =============
    public void SaveBackpackData()
    {
        PlayerPrefs.SetInt("BackpackCount", items.Count);
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null)
            {
                PlayerPrefs.SetInt($"Item_{i}_Type", (int)items[i].itemType);
                PlayerPrefs.SetInt($"Item_{i}_Count", items[i].count);
            }
            else PlayerPrefs.SetInt($"Item_{i}_Type", -1);
        }
        PlayerPrefs.Save();
    }

    public void LoadBackpackData()
    {
        if (!PlayerPrefs.HasKey("BackpackCount")) return;
        for (int i = 0; i < gridCount; i++)
        {
            int type = PlayerPrefs.GetInt($"Item_{i}_Type");
            if (type == -1) { items[i] = null; continue; }
            items[i] = new Item();
            items[i].itemType = (ItemType)type;
            items[i].count = PlayerPrefs.GetInt($"Item_{i}_Count");
            items[i].canStack = type <= 2; // 药品可堆叠
            items[i].maxStack = 99;
        }
    }
}