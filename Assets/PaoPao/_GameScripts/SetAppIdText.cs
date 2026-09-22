using PaoPao;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetAppIdText : MonoBehaviour
{

    public string start = "";
    private void Awake()
    {
        gameObject.GetComponent<Text>().text = start + AppSetting.Instance.AppName;
    }
}
