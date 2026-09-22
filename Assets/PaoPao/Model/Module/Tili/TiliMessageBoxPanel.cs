using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PaoPao

{

    public class TiliMessageBoxPanel : MonoBehaviour
    {
        public static void ShowPanel()
        {
            var panelObject = FindObjectOfType<TiliMessageBoxPanel>(true);
            if (panelObject == null)
            {
                GameObject.Instantiate(TiliResource.Instance.TiliMessageBoxPanel);
            }
            else
            {
                panelObject.GetComponent<Canvas>().enabled = true;
            }
        }
        public void Refill()
        {
            Game.Scene.ShowAd(() =>
            {

                ModuleManager.Instance.GetModule<TiliModule>().FillTili();

                NoticeTextPanel.SetText("ÌåÁ¦ÒÑÂú");

                Close();
            });
        }
        public void Close()
        {
            GetComponent<Canvas>().enabled = false;

          
        }
    }


}
