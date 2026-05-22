using UnityEngine;

// 道具类型（严格对应你的设计文档）
public enum ItemType
{
    Medicine_Lv1,   // 初级药品
    Medicine_Lv2,   // 中级药品
    Medicine_Lv3,   // 高级药品
    Staff_Lv1,      // 1级法杖(初始)
    Staff_Lv2,      // 2级法杖
    Staff_Lv3,      // 3级法杖
    TalentPoint     // 天赋点道具
}

// 道具数据（可序列化，Unity面板可配置）
[System.Serializable]
public class Item
{
    public ItemType itemType;
    public string itemName;
    public int count;          // 数量（药品堆叠）
    public bool canStack;      // 是否可堆叠
    public int maxStack;       // 最大堆叠数
    public Sprite icon;        // 道具图标
}

// 商店商品配置
[System.Serializable]
public class ShopItem
{
    public Item item;          // 道具
    public int price;          // 价格
}