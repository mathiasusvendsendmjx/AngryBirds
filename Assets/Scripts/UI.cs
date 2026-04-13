using System;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    public GameObject clearedText;
    public GameObject failedText;
    public GameObject retryButton;
    public Button nextLevelButton;
    public Button previousLevelButton;
    
    private LevelManager _levelManager;

    private void Start()
    {
        _levelManager = FindAnyObjectByType<LevelManager>();
        if (!_levelManager.IsPreviousLevelDefined()) previousLevelButton.interactable = false;
        if (!_levelManager.IsNextLevelDefined()) nextLevelButton.interactable = false;
    }

    public void ReloadLevel()
    {
        _levelManager.Reload();
    }

    public void NextLevel()
    {
        _levelManager.LoadNextLevel();
    }

    public void PreviousLevel()
    {
        _levelManager.LoadPreviousLevel();
    }

    public void ShowClearedUI()
    {
        clearedText.SetActive(true);
        retryButton.SetActive(true);
    }

    public void ShowFailedUI()
    {
        failedText.SetActive(true);
        retryButton.SetActive(true);
    }
}
