
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

public class Menu : MonoBehaviour
{
    [SerializeField] GameObject PlayButton;
    [SerializeField] GameObject LevelButton;
    [SerializeField] GameObject[] Levels;


    private void Start()
    {
        foreach (GameObject level in Levels)
        {
            level.SetActive(false);
        }
    }

    public void ShowLevels()
    {
        for (int i = 0; i < Levels.Length; i++)
        {
            if (YG2.saves.levelsOpened >= i)
            {
                Levels[i].SetActive(true);
            }
        }
        PlayButton.SetActive(false);
        LevelButton.SetActive(true);
    }

    public void PlayLevel(GameObject levelText)
    {
        SceneManager.LoadScene(int.Parse(levelText.name));
    }
}
