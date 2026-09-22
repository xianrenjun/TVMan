using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace PaoPao
{
    public class NoticeTextPanel : MonoBehaviour
    {

        [SerializeField]
        Text text1;
        [SerializeField]
        Text text2;
        private void Awake()
        {

            var arr = gameObject.GetComponentsInChildren<Text>();
            text1 = arr[0];
            text2 = arr[1];
        }

        public static void SetText(string msg)
        {
            var instance = GameObject.FindObjectOfType<NoticeTextPanel>(true);
            if (instance)
            {
                instance.gameObject.GetComponent<Canvas>().enabled = true;
                instance.text1.text = msg;
                instance.text2.text = msg;
                //显示3秒后隐藏
                instance.StopAllCoroutines();
                instance.StartCoroutine(instance.HideAfterDelay(3));
            }
        }

        private IEnumerator HideAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            gameObject.GetComponent<Canvas>().enabled = false;
        }

    }

}
