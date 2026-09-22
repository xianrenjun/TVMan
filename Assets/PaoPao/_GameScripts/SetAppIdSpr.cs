using PaoPao;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetAppIdSpr : MonoBehaviour
{

    public List<Sprite> sprites = new List<Sprite>();
    private void Awake()
    {
        gameObject.GetComponent<Image>().sprite = sprites[AppSetting.Instance.SprId];
    }
}
