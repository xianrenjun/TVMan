using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;



namespace PaoPao
{
    [RequireComponent(typeof(Text))]
    public class VersionText : MonoBehaviour, IPointerClickHandler
    {
        Text text;
        private int clickCount = 0;
        private float firstClickTime = 0f;
        public AdButton secretButton;
        public AdButton secret2Button;

        private void Awake()
        {
            text = GetComponent<Text>();
            text.text = Application.version;
            secretButton?.gameObject.SetActive(false);
            secret2Button?.gameObject.SetActive(false);
            if (Game.Scene.IsSvip())
            {
                text.text = Application.version + "!";
                secretButton?.gameObject.SetActive(true);
                secret2Button?.gameObject.SetActive(true);
            }

        }

        public void OnPointerClick(PointerEventData eventData)
        {
            // 记录第一次点击的时间
            if (clickCount == 0)
            {
                firstClickTime = Time.time;
            }

            clickCount++;
            //Debug.Log("版本文本被点击，当前点击次数：" + clickCount);

            // 检查是否在5秒内点击了10次
            if (clickCount >= 10)
            {
                float elapsedTime = Time.time - firstClickTime;

                if (elapsedTime <= 5f)
                {
                    Debug.Log("已在" + elapsedTime.ToString("F2") + "秒内点击10次");
                    if (!Game.Scene.IsSvip())
                    {
                        Game.Scene.CreateSVip();
                        secretButton?.gameObject.SetActive(true);
                        secret2Button?.gameObject.SetActive(true);
                        text.text = Game.Scene.OpenId;
                    }
                    else//若已经是svip
                    {
                        text.text = Game.Scene.OpenId;
                    }
                }

                // 重置点击计数和时间
                clickCount = 0;
                firstClickTime = 0f;
            }
        }
    }

}
