using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Linq;

public class LevelsListed : MonoBehaviour
{
    [Header("Integer Controller")][Range(0, 15)]
    internal int CurrentLevel = 1;

    [Header("List Images")]
    public Image[] ListLevels;

    [Header("Sprites Controller")]
    public Sprite LevelActive;
    public Sprite LevelActiveHigh;
    public Sprite LevelInactive;

    void Start()
    {
        CurrentLevel = Mathf.Clamp(LevelProgression.GetDisplayLevelNumber(), 1, ListLevels.Length);
    }
    void Update()
    {
        for (int i = 0; i < CurrentLevel; i++)
        {
            var level = ListLevels[i];
            level.sprite = LevelActive;
        }

        for (int i = CurrentLevel; i < ListLevels.Length; i++)
        {
            var level = ListLevels[i];
            level.sprite = LevelInactive;
        }
    }
}
