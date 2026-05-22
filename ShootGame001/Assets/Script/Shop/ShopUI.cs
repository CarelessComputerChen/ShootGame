using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    public static ShopUI Instance;

    [Header("商店面板")]
    public GameObject shopPanel;
    public GridLayoutGroup shopGrid;
    public GameObject shopItemPrefab;
    public TextMeshProUGUI goldText;

    private List<GameObject> itemUIs = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
        shopPanel.SetActive(false);
    }

    private void Start()
    {
        CreateShopUI();
    }

    // 创建商品UI
    void CreateShopUI()
    {
        foreach (var item in ShopManager.Instance.shopItems)
        {
            GameObject g = Instantiate(shopItemPrefab, shopGrid.transform);
            TextMeshProUGUI text = g.GetComponentInChildren<TextMeshProUGUI>();
            Button btn = g.GetComponent<Button>();
            text.text = $"{item.item.itemName}\n价格：{item.price}";

            // 购买事件
            int index = itemUIs.Count;
            btn.onClick.AddListener(() =>
            {
                if (ShopManager.Instance.BuyItem(index)) RefreshUI();
            });

            itemUIs.Add(g);
        }
        RefreshUI();
    }

    // 刷新：金币不足按钮置灰
    public void RefreshUI()
    {
        goldText.text = $"金币：{GameManager.Instance.currentGold}";
        for (int i = 0; i < itemUIs.Count; i++)
        {
            Button btn = itemUIs[i].GetComponent<Button>();
            btn.interactable = GameManager.Instance.currentGold >= ShopManager.Instance.shopItems[i].price;
        }
    }


    // 打开/关闭商店
    public void ToggleShop()
    {
        bool isActive = !shopPanel.activeSelf;
        shopPanel.SetActive(isActive);

        if (isActive)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
            ToggleShop();
    }
}