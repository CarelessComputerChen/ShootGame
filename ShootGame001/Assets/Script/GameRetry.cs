using UnityEngine;
using UnityEngine.SceneManagement;

public class GameRetry : MonoBehaviour
{
    [Header("UI 设置")]
    [Tooltip("拖入重玩面板（通常是一个包含按钮的 UI Panel）")]
    public GameObject retryPanel;

    [Tooltip("是否在游戏暂停时显示鼠标光标")]
    public bool showCursorOnPause = true;

    private bool isPaused = false;

    // 由外部（如玩家死亡逻辑）调用此方法，触发暂停并显示重玩面板
    public void TriggerGameOver()
    {
        if (isPaused) return;
        isPaused = true;

        // 暂停游戏（物理、Update 等受影响）
        Time.timeScale = 0f;

        // 显示重玩面板
        if (retryPanel != null)
            retryPanel.SetActive(true);

        // 光标设置
        if (showCursorOnPause)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // 由重玩按钮的 OnClick 事件调用
    public void RestartScene()
    {
        // 恢复时间流速
        Time.timeScale = 1f;

        // 重新加载当前激活的场景
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 可选：如果需要在重玩面板显示时按 Esc 等键继续，可添加如下方法
    public void ResumeGame()
    {
        if (!isPaused) return;
        isPaused = false;

        Time.timeScale = 1f;
        if (retryPanel != null)
            retryPanel.SetActive(false);
    }

    // 辅助：在编辑器中按空格键模拟死亡（测试用，正式发布时可删除）
    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Space) && !isPaused)
        {
            TriggerGameOver();
        }
#endif
    }
}