using System;
using YG;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePanels : MonoBehaviour
{
    private GameObject _player;
    private Unit _playerUnit;
    private PlayerController _playerController;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletedPanel;
    [SerializeField] private GameObject introPanel;
    
    public string rewardID;

    private void OnEnable()
    {
        YG2.onRewardAdv += OnReward;
        _player = GameObject.FindGameObjectWithTag("Player");
        _playerUnit = _player.GetComponent<Unit>();
        _playerController = _player.GetComponent<PlayerController>();
        _playerUnit.OnDead += ShowGameOverPanel;
        _playerController.OnLevelEnd += ShowLevelCompletedPanel;
        _playerController.OnTrap += ShowGameOverPanel;
        _playerController.OnLevelEnd += CountLevelCompleted;
    }
    

    public void CountLevelCompleted()
    {
        if (SceneManager.GetActiveScene().buildIndex > YG2.saves.levelsOpened)
        { 
            YG2.saves.levelsOpened++;  
            YG2.SaveProgress();
        }
    }
    public void RestartLevel()
    {
        YG2.InterstitialAdvShow();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        YG2.InterstitialAdvShow();
        SceneManager.LoadScene(0);
    }

    public void NextLevel()
    {
        YG2.InterstitialAdvShow();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
    

    public void SkipLevel()
    {
        YG2.RewardedAdvShow( "SkipLevel");
    }

    private void OnReward(string id)
    {
        if (id == "SkipLevel")
        {
            NextLevel();
        }
    }

    private void ShowGameOverPanel()
    {
        StartCoroutine(ShowGameOverCoroutine());
    }
    private void ShowLevelCompletedPanel()
    {
        StartCoroutine(ShowLevelCompletedCoroutine());
    }
    private IEnumerator ShowGameOverCoroutine()
    {
        yield return new WaitForSeconds(2f);
        gameOverPanel.SetActive(true);
    }
    private IEnumerator ShowLevelCompletedCoroutine()
    {
        yield return new WaitForSeconds(2f);
        levelCompletedPanel.SetActive(true);
    }

    public void DestroyIntroPanel()
    {
        _playerUnit.isMerging = false;
        Destroy(introPanel);
    }

    private void OnDisable()
    {
        YG2.onRewardAdv -= OnReward;
        _playerController.OnLevelEnd -= ShowLevelCompletedPanel;
        _playerUnit.OnDead -= ShowGameOverPanel;
        _playerController.OnTrap -= ShowGameOverPanel;
        _playerController.OnLevelEnd -= CountLevelCompleted;

    }
}
