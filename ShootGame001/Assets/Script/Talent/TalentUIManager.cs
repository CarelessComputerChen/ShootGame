using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TalentUIManager : MonoBehaviour
{
    // 单例（方便外部调用面板）
    public static TalentUIManager Instance;

    [Header("通用UI")]
    public TextMeshProUGUI talentPointsText; // 显示当前天赋点
    // 面板控制
    public GameObject talentPanel; // 绑定你的TalentPanel根物体
    public Button closeButton;     // 绑定关闭按钮
    public KeyCode openTalentKey = KeyCode.T; // 快捷键打开面板

    [Header("攻击力天赋UI")]
    public TextMeshProUGUI attackPowerNameText;
    public TextMeshProUGUI attackPowerDescText;
    public TextMeshProUGUI attackPowerLevelText;
    public Button attackPowerUpgradeBtn;
    public TextMeshProUGUI attackPowerCostText; // 消耗文本

    [Header("攻速天赋UI")]
    public TextMeshProUGUI attackSpeedNameText;
    public TextMeshProUGUI attackSpeedDescText;
    public TextMeshProUGUI attackSpeedLevelText;
    public Button attackSpeedUpgradeBtn;
    public TextMeshProUGUI attackSpeedCostText; // 消耗文本

    [Header("血量天赋UI")]
    public TextMeshProUGUI hpNameText;
    public TextMeshProUGUI hpDescText;
    public TextMeshProUGUI hpLevelText;
    public Button hpUpgradeBtn;
    public TextMeshProUGUI hpCostText; // 消耗文本

    [Header("击退天赋UI")]
    public TextMeshProUGUI knockbackNameText;
    public TextMeshProUGUI knockbackDescText;
    public TextMeshProUGUI knockbackLevelText;
    public Button knockbackUpgradeBtn;
    public TextMeshProUGUI knockbackCostText; // 消耗文本

    [Header("反弹天赋UI")]
    public TextMeshProUGUI bounceNameText;
    public TextMeshProUGUI bounceDescText;
    public TextMeshProUGUI bounceLevelText;
    public Button bounceUpgradeBtn;
    public TextMeshProUGUI bounceCostText; // 消耗文本

    [Header("多发天赋UI")]
    public TextMeshProUGUI multiShotNameText;
    public TextMeshProUGUI multiShotDescText;
    public TextMeshProUGUI multiShotLevelText;
    public Button multiShotUpgradeBtn;
    public TextMeshProUGUI multiShotCostText; // 消耗文本

    // 面板状态标记
    private bool _isPanelOpen = false;

    private void Awake()
    {
        // 单例初始化
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 初始化面板状态 + 绑定关闭按钮
        if (talentPanel != null)
        {
            talentPanel.SetActive(false); // 默认隐藏
        }
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseTalentPanel);
        }

        // 初始化UI数据
        InitTalentUI();

        // 绑定按钮事件
        attackPowerUpgradeBtn.onClick.AddListener(() => UpgradeTalent(TalentType.AttackPowerUp));
        attackSpeedUpgradeBtn.onClick.AddListener(() => UpgradeTalent(TalentType.AttackSpeedUp));
        hpUpgradeBtn.onClick.AddListener(() => UpgradeTalent(TalentType.MaxHPUp));
        knockbackUpgradeBtn.onClick.AddListener(() => UpgradeTalent(TalentType.KnockbackUp));
        bounceUpgradeBtn.onClick.AddListener(() => UpgradeTalent(TalentType.BounceCountUp));
        multiShotUpgradeBtn.onClick.AddListener(() => UpgradeTalent(TalentType.MultiShot));

        // 每帧更新天赋点
        InvokeRepeating("UpdateTalentPointsText", 0, 0.1f);
    }

    private void Update()
    {
        // 快捷键打开/关闭面板
        if (Input.GetKeyDown(openTalentKey))
        {
            ToggleTalentPanel();
        }
    }

    // 打开/关闭面板
    public void ToggleTalentPanel()
    {
        _isPanelOpen = !_isPanelOpen;
        talentPanel.SetActive(_isPanelOpen);

        // 鼠标显示/隐藏（适配第一人称视角）
        Cursor.lockState = _isPanelOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = _isPanelOpen;
    }

    // 关闭面板（绑定关闭按钮）
    private void CloseTalentPanel()
    {
        _isPanelOpen = false;
        talentPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 初始化所有天赋UI
    public void InitTalentUI()
    {
        UpdateTalentUI(TalentType.AttackPowerUp, attackPowerNameText, attackPowerDescText, attackPowerLevelText, attackPowerCostText);
        UpdateTalentUI(TalentType.AttackSpeedUp, attackSpeedNameText, attackSpeedDescText, attackSpeedLevelText, attackSpeedCostText);
        UpdateTalentUI(TalentType.MaxHPUp, hpNameText, hpDescText, hpLevelText, hpCostText);
        UpdateTalentUI(TalentType.KnockbackUp, knockbackNameText, knockbackDescText, knockbackLevelText, knockbackCostText);
        UpdateTalentUI(TalentType.BounceCountUp, bounceNameText, bounceDescText, bounceLevelText, bounceCostText);
        UpdateTalentUI(TalentType.MultiShot, multiShotNameText, multiShotDescText, multiShotLevelText, multiShotCostText);
    }

    // 更新单个天赋的UI展示（含消耗文本）
    private void UpdateTalentUI(TalentType type, TextMeshProUGUI nameText, TextMeshProUGUI descText, TextMeshProUGUI levelText, TextMeshProUGUI costText)
    {
        TalentConfig talent = TalentData.Instance.GetTalentConfig(type);
        if (talent == null) return;

        // 名称
        nameText.text = talent.talentName;
        // 描述（拼接当前加成）
        string bonus = TalentData.Instance.GetTalentTotalBonus(type);
        descText.text = $"{talent.talentDesc}（当前：{bonus}）";
        // 等级（当前/最大）
        levelText.text = $"{talent.currentLevel}/{talent.maxLevel}";

        // 显示消耗文本
        if (costText != null)
        {
            costText.text = $"消耗：{talent.costPerLevel}天赋点";
        }

        // 按钮状态：满级/天赋点不足则置灰
        Button btn = GetButtonByType(type);
        if (btn != null)
        {
            bool isMaxLevel = talent.currentLevel >= talent.maxLevel;
            bool hasEnoughPoints = GameManager.Instance.GetTalentPoints() >= talent.costPerLevel;
            btn.interactable = !isMaxLevel && hasEnoughPoints;
        }
    }

    // 升级天赋按钮点击事件
    private void UpgradeTalent(TalentType type)
    {
        bool success = TalentData.Instance.UpgradeTalent(type);
        if (success)
        {
            // 升级成功后更新对应UI
            switch (type)
            {
                case TalentType.AttackPowerUp:
                    UpdateTalentUI(type, attackPowerNameText, attackPowerDescText, attackPowerLevelText, attackPowerCostText);
                    break;
                case TalentType.AttackSpeedUp:
                    UpdateTalentUI(type, attackSpeedNameText, attackSpeedDescText, attackSpeedLevelText, attackSpeedCostText);
                    break;
                case TalentType.MaxHPUp:
                    UpdateTalentUI(type, hpNameText, hpDescText, hpLevelText, hpCostText);
                    break;
                case TalentType.KnockbackUp:
                    UpdateTalentUI(type, knockbackNameText, knockbackDescText, knockbackLevelText, knockbackCostText);
                    break;
                case TalentType.BounceCountUp:
                    UpdateTalentUI(type, bounceNameText, bounceDescText, bounceLevelText, bounceCostText);
                    break;
                case TalentType.MultiShot:
                    UpdateTalentUI(type, multiShotNameText, multiShotDescText, multiShotLevelText, multiShotCostText);
                    break;
            }
        }
    }

    // 更新天赋点显示
    private void UpdateTalentPointsText()
    {
        talentPointsText.text = $"天赋点：{GameManager.Instance.GetTalentPoints()}";
    }

    // 根据天赋类型获取对应按钮
    private Button GetButtonByType(TalentType type)
    {
        switch (type)
        {
            case TalentType.AttackPowerUp: return attackPowerUpgradeBtn;
            case TalentType.AttackSpeedUp: return attackSpeedUpgradeBtn;
            case TalentType.MaxHPUp: return hpUpgradeBtn;
            case TalentType.KnockbackUp: return knockbackUpgradeBtn;
            case TalentType.BounceCountUp: return bounceUpgradeBtn;
            case TalentType.MultiShot: return multiShotUpgradeBtn;
            default: return null;
        }
    }

    // 防止退出面板后鼠标未锁定
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && _isPanelOpen)
        {
            CloseTalentPanel();
        }
    }
}