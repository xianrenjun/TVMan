using PaoPao;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyManager : MonoBehaviour
{
    [Header("Controller Manager")]
    public UiLobbyManager ManagerLobby;
    public UiMainLobby MainLobby;

    [Header("Ui Controller")]
    public TextMeshProUGUI UILevel;

    [Header("Text UI")]
    public TextMeshProUGUI Coins;
    public TextMeshProUGUI Gems;

    [Header("UiM")]
    public GameObject[] UIM;

    [Header("Objects List")]
    public Object[] ListObjects;

    private void Start()
    {
        UILevel.text = "¹Ø¿¨ " + LevelProgression.GetDisplayLevelNumber();
        if (PlayerPrefs.GetString("FirstLaunchHome") == "")
        {
            foreach (GameObject o in ListObjects) { o.SetActive(false); }
        }
        else if (PlayerPrefs.GetString("FirstLaunchHome") == "Done")
        {
            foreach (GameObject o in ListObjects) { o.SetActive(true); }
        }
    }
    private void Update()
    {
        Coins.text = PlayerPrefs.GetInt("Coins") + "";
        Gems.text = PlayerPrefs.GetInt("Gems") + "";
        if (PlayerPrefs.GetInt("Level") > 2)
        {
            foreach (GameObject MM in UIM)
            {
                MM.SetActive(true);
            }
        }
    }
    public void StartGame()
    {
        bool result = ModuleManager.Instance.GetModule<TiliModule>().ConsumeTili();
        if (!result) return;

        UIController ControllerUI = FindAnyObjectByType<UIController>();
        PlayerPrefs.SetString("FirstLaunchHome", "Done");
        //StartCoroutine(LoadingGame());
        ControllerUI.SetActivateCloud();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    ///////////
    IEnumerator LoadingGame()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
