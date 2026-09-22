using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComponentnUI : MonoBehaviour
{
    [Header("Panels List")]
    public GameObject PanelSettings;

    [Header("Boolean Manager")]
    internal bool CheckSettings = false;

    public void OpenSettings()
    {
        CheckSettings = !CheckSettings;
        if (CheckSettings)
        {
            PanelSettings.SetActive(true);
            Time.timeScale = 0f;
        }
        else if (!CheckSettings)
        {
            PanelSettings.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
