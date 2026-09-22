using PaoPao;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetAppIdScaleX : MonoBehaviour
{

    private void Awake()
    {
        int result = 1 - 2 * AppSetting.Instance.SprId;
        transform.localScale = new Vector3(result, transform.localScale.y, transform.localScale.z);
    }
}
