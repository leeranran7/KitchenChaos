using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePauseUI : MonoBehaviour
{
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button rusumeButton;
    [SerializeField] private Button optionButton;
    [SerializeField] private OptionsUI optionsUI;

    private void Awake()
    {
        mainMenuButton.onClick.AddListener(() =>
        { Loader.Load(Loader.Scene.MainMenuScene);
        });
        rusumeButton.onClick.AddListener(() =>
        {
            GameManager.Instance.TogglePauseGame();
        });
        optionButton.onClick.AddListener(() =>
        {
            Hide();
            optionsUI.Show(Show);
        });

        Time.timeScale = 1f;//暂停页面返回主菜单时取消暂停状态
    }
    private void Start()
    {
        GameManager.Instance.OnGamePaused += GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnPaused += GameManager_OnGameUnPaused;
        Hide();
    }

    private void GameManager_OnGameUnPaused(object sender, System.EventArgs e)
    {
        Hide();
    }

    private void GameManager_OnGamePaused(object sender, System.EventArgs e)
    {
        Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }


}
