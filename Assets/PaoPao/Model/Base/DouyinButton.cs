using System.Collections;
using System.Collections.Generic;
using TTSDK;
using UnityEngine;



namespace PaoPao
{
    public class DouyinButton : MonoBehaviour
    {
        public void Awake()
        {
            gameObject.SetActive(!Game.Scene.IsSidebar);
        }
    }
}

