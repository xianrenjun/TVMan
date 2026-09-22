using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace PaoPao

{

    public class TiliIndicatorPanel : MonoBehaviour
    {
        public Text timeText;
        public Text count;

        private void Start()
        {
            RefreshUI();
            StartCoroutine(UpdateTimeCoroutine());
        }
        IEnumerator UpdateTimeCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(1);
                RefreshUI();
            }
        }
        public void RefreshUI()
        {
            SetCount(ModuleManager.Instance.GetModule<TiliModule>().GetCurrentTili());
            // 假设TiliModule有一个GetRemainingTime()方法来获取剩余时间
            SetTime(ModuleManager.Instance.GetModule<TiliModule>().GetNextRecoverTimeInSeconds());
        }

        private void SetCount(int currentCount)
        {
            count.text = currentCount.ToString();
        }

        private void SetTime(int remainingTime)
        {
            if (ModuleManager.Instance.GetModule<TiliModule>().GetCurrentTili() >= TiliModule.MAX_TILI)
            {
                timeText.text = "满体力";
            }
            else
            {
                // 将剩余时间格式化为分钟:秒的形式
                int minutes = Mathf.FloorToInt(remainingTime / 60);
                int seconds = Mathf.FloorToInt(remainingTime % 60);
                timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }

        }
    }


}
