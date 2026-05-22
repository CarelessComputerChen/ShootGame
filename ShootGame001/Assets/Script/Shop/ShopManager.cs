using UnityEngine;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("商店商品（按你的设计文档配置）")]
    public List<ShopItem> shopItems = new List<ShopItem>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        InitShopItems();
    }

    // 初始化商品（严格对应你的表格）
    void InitShopItems()
    {
        shopItems.Clear();
        // 初级药品 20金币
        shopItems.Add(new ShopItem { item = new Item { itemType = ItemType.Medicine_Lv1, itemName = "初级药品", canStack = true, maxStack = 99, count = 1 }, price = 20 });
        // 中级药品 50金币
        shopItems.Add(new ShopItem { item = new Item { itemType = ItemType.Medicine_Lv2, itemName = "中级药品", canStack = true, maxStack = 99, count = 1 }, price = 50 });
        // 高级药品 100金币
        shopItems.Add(new ShopItem { item = new Item { itemType = ItemType.Medicine_Lv3, itemName = "高级药品", canStack = true, maxStack = 99, count = 1 }, price = 100 });
        // 2级法杖 200金币
        shopItems.Add(new ShopItem { item = new Item { itemType = ItemType.Staff_Lv2, itemName = "2级法杖", canStack = false, count = 1 }, price = 200 });
        // 3级法杖 500金币
        shopItems.Add(new ShopItem { item = new Item { itemType = ItemType.Staff_Lv3, itemName = "3级法杖", canStack = false, count = 1 }, price = 500 });
        // 天赋点 100金币
        shopItems.Add(new ShopItem { item = new Item { itemType = ItemType.TalentPoint, itemName = "天赋点", canStack = true, maxStack = 99, count = 1 }, price = 100 });
    }

    // 购买商品
    public bool BuyItem(int index)
    {
        if (index < 0 || index >= shopItems.Count) return false;
        ShopItem shopItem = shopItems[index];

        // 金币不足
        if (!GameManager.Instance.SpendGold(shopItem.price))
        {
            Debug.Log("金币不足！");
            return false;
        }

        // 添加到背包
        bool success = BackpackManager.Instance.AddItem(shopItem.item);
        if (success)
        {
            // 刷新背包 UI
            if (BackpackUI.Instance != null)
                BackpackUI.Instance.RefreshUI();

            // 可选：刷新商店 UI 中的金币显示（如果你已经在其他地方刷新了，可以不加）
            if (ShopUI.Instance != null)
                ShopUI.Instance.RefreshUI();
        }
        return success;
    }
}
