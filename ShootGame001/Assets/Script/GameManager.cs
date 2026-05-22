using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("经济系统")]
    public int currentGold = 0;
    [Header("天赋系统")]
    public int currentTalentPoints = 5; // 当前天赋点
    [Header("关卡系统（4.1新增）")]
    public int currentLevel = 1; // 当前关卡
    public int maxLevel = 10; // 普通关卡最大10层
    public int maxClearLevel = 1; // 最高通关层数
    public bool isEndlessMode = false; // 是否无尽模式
    public int endlessWave = 1; // 无尽波数
    public bool isLevelCleared = false; // 当前关卡是否通关

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadGameData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // 按 F2 键 +10 天赋点
        if (Input.GetKeyDown(KeyCode.F2))
        {
            AddTalentPoints(10);
            Debug.Log("已增加10天赋点！当前：" + currentTalentPoints);
        }
    }

    // 金币逻辑
    public void AddGold(int amount)
    {
        currentGold += amount;
        Debug.Log("当前金币：" + currentGold);
        SaveGameData();
    }

    public bool SpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            SaveGameData();
            return true;
        }
        Debug.Log("金币不足！");
        return false;
    }

    // 天赋点逻辑
    public void AddTalentPoints(int amount)
    {
        currentTalentPoints += amount;
        Debug.Log($"获得{amount}天赋点，当前：{currentTalentPoints}");
        SaveGameData();
    }

    public bool SpendTalentPoints(int amount)
    {
        if (currentTalentPoints >= amount)
        {
            currentTalentPoints -= amount;
            SaveGameData();
            return true;
        }
        Debug.Log("天赋点不足！");
        return false;
    }

    public int GetTalentPoints()
    {
        return currentTalentPoints;
    }

    // 关卡逻辑
    public void GoToNextLevel()
    {
        if (isEndlessMode) return;

        currentLevel++;
        isLevelCleared = false;

        if (currentLevel > maxClearLevel)
        {
            maxClearLevel = currentLevel;
        }

        if (currentLevel > maxLevel)
        {
            Debug.Log("🎉 普通关卡全部通关！");
            LevelUIManager.Instance.ShowSettlementPanel(true);
            return;
        }

        SaveGameData();
        LevelManager.Instance.StartLevel(currentLevel);
    }

    public void ResetCurrentLevel()
    {
        isLevelCleared = false;
        if (isEndlessMode) endlessWave = 1;
        LevelManager.Instance.StartLevel(currentLevel);
    }

    public void OnLevelClear()
    {
        isLevelCleared = true;
        int rewardGold = 50 + (currentLevel - 1) * 20;
        AddGold(rewardGold);
        AddTalentPoints(1);

        Debug.Log($"✅ 通关第{currentLevel}层！获得金币{rewardGold}，天赋点+1");
        LevelUIManager.Instance.ShowSettlementPanel(true);
    }

    // 【合并版】保存所有数据（金币+天赋+关卡）- 唯一的保存方法
    public void SaveGameData()
    {
        PlayerPrefs.SetInt("CurrentGold", currentGold);
        PlayerPrefs.SetInt("CurrentTalentPoints", currentTalentPoints);
        PlayerPrefs.SetInt("CurrentLevel", currentLevel);
        PlayerPrefs.SetInt("MaxClearLevel", maxClearLevel);
        PlayerPrefs.SetInt("EndlessWave", endlessWave);
        PlayerPrefs.Save();
    }

    // 【合并版】加载所有数据 - 唯一的加载方法
    public void LoadGameData()
    {
        currentGold = PlayerPrefs.GetInt("CurrentGold", 0);
        currentTalentPoints = PlayerPrefs.GetInt("CurrentTalentPoints", 5);
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        maxClearLevel = PlayerPrefs.GetInt("MaxClearLevel", 1);
        endlessWave = PlayerPrefs.GetInt("EndlessWave", 1);
    }
}