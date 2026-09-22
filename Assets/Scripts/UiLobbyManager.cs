using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiLobbyManager : MonoBehaviour
{
    [Header("Levels")]
    public GameObject[] ListLevelOne;
    public GameObject[] ListLevelTwo;
    public GameObject[] ListLevelThree;

    [Header("List levels")]
    public GameObject[] ListLevels;

    private void Awake()
    {
        int listIndex = Mathf.Clamp(LevelProgression.GetDisplayLevelNumber() - 1, 0, ListLevels.Length - 1);
        ListLevels[listIndex].gameObject.SetActive(true);
        if (PlayerPrefs.GetInt("Setting") == 00)
        {
            PlayerPrefs.SetString("Music", "1");
            PlayerPrefs.SetString("Sound", "1");
            PlayerPrefs.SetString("Haptic", "0");
            PlayerPrefs.SetInt("Setting", 11);
        }
    }
}
