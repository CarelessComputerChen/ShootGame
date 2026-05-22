using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BackpackUI : MonoBehaviour
{
    public static BackpackUI Instance;

    [Header("背包面板")]
    public GameObject backpackPanel;
    public GridLayoutGroup grid;          // 10格容器
    public GameObject gridPrefab;         // 格子预制体
    private List<GameObject> grids = new List<GameObject>();

    private void Awake()
    {
        Instance = this;

        backpackPanel.SetActive(false);
    }
    private void Start()
    {
        CreateGrids();
    }
    // 创建10个格子
    void CreateGrids()
    {
        for (int i = 0; i < 10; i++)
        {
            GameObject g = Instantiate(gridPrefab, grid.transform);
            int index = i;
            g.GetComponent<Button>().onClick.AddListener(() => BackpackManager.Instance.UseItem(index));
            grids.Add(g);
        }
        RefreshUI();
    }

    // 刷新背包UI
    public void RefreshUI()
    {
        for (int i = 0; i < 10; i++)
        {
            TextMeshProUGUI text = grids[i].GetComponentInChildren<TextMeshProUGUI>();
            Item item = BackpackManager.Instance.items[i];
            if (item != null)
                text.text = $"({item.itemName})\n{item.count}";  // 修正这里
            else
                text.text = "空";
        }
    }

    // 打开/关闭背包

    public void ToggleBackpack()
    {
        bool isActive = !backpackPanel.activeSelf;
        backpackPanel.SetActive(isActive);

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
        if (Input.GetKeyDown(KeyCode.X))
            ToggleBackpack();
    }
}