using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartToGame : MonoBehaviour
{
    public string gameSceneName = "Game";
    // 把你的StartUI面板拖进来
    public GameObject startUI;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        // 第一步：隐藏UI
        startUI.SetActive(false);
        Debug.Log("UI已隐藏，跳转场景...");
        // 第二步：跳转
        SceneManager.LoadScene(gameSceneName);
    }
}