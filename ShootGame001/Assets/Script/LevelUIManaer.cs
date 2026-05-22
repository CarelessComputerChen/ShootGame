using UnityEngine;
using TMPro;

public class LevelUIManager : MonoBehaviour
{
    public static LevelUIManager Instance;

    [Header("游戏界面文本（拖入你的UI对象）")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI remainingEnemiesText;

    [Header("结算面板（可选）")]
    public GameObject settlementPanel;
    public TextMeshProUGUI settlementTitle;
    public TextMeshProUGUI settlementRewardText;

    [Header("游戏面板")]
    public GameObject gamePanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void UpdateLevelText(int level)
    {
        if (levelText == null) return;
        if (GameManager.Instance.isEndlessMode)
            levelText.text = $"波数：{level}";
        else
            levelText.text = $"层数：{level}";
    }

    public void UpdateRemainingEnemiesText(int count)
    {
        if (remainingEnemiesText == null) return;
        remainingEnemiesText.text = $"剩余敌人：{count}";
    }

    public void ShowSettlementPanel(bool isWin)
    {
        if (settlementPanel == null) return;
        settlementPanel.SetActive(true);

        if (isWin)
        {
            settlementTitle.text = "🎉 关卡通关！";
            int rewardGold = 50 + (GameManager.Instance.currentLevel - 1) * 20;
            settlementRewardText.text = $"获得金币：{rewardGold}\n获得天赋点：1";
        }
        else
        {
            settlementTitle.text = "💀 游戏失败！";
            settlementRewardText.text = $"当前层数：{GameManager.Instance.currentLevel}\n获得金币：0";
        }
    }

    public void HideAllPanels()
    {
        gamePanel.SetActive(false);
        if (settlementPanel != null) settlementPanel.SetActive(false);
    }

    public void ShowGamePanel()
    {
        HideAllPanels();
        gamePanel.SetActive(true);
    }

    // ====================== 你要的按钮方法 全部放在这里 ======================
    // 普通模式
    public void StartNormalMode()
    {
        GameManager.Instance.isEndlessMode = false;
        LevelUIManager.Instance.ShowGamePanel();
        LevelManager.Instance.StartLevel(GameManager.Instance.currentLevel);
    }

    // 无尽模式
    public void StartEndlessMode()
    {
        GameManager.Instance.isEndlessMode = true;
        LevelUIManager.Instance.ShowGamePanel();
        LevelManager.Instance.StartLevel(1);
    }

    // 下一关
    public void OnNextLevel()
    {
        GameManager.Instance.GoToNextLevel();
        LevelUIManager.Instance.HideAllPanels();
        LevelUIManager.Instance.ShowGamePanel();
    }

    // 重玩
    public void OnRetryLevel()
    {
        GameManager.Instance.ResetCurrentLevel();
        LevelUIManager.Instance.HideAllPanels();
        LevelUIManager.Instance.ShowGamePanel();
    }
}