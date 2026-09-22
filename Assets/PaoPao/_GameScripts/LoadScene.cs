using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadScene : MonoBehaviour
{
    [Header("粉色背景UI")]
    public Image bgPink;
    [Header("总等待时间(秒)")]
    public float totalWaitTime = 3f;
    [Header("虚化停止的透明度（不要等于0！建议0.2~0.4）")]
    [Range(0.01f, 0.9f)]
    public float fadeStopAlpha = 0.3f;
    [Header("目标场景名字")]
    public string targetScene = "Game";

    void Start()
    {
        StartCoroutine(FakeLoadingCoroutine());
    }

    IEnumerator FakeLoadingCoroutine()
    {
        float timer = 0;
        Color originColor = bgPink.color;

        while (timer < totalWaitTime)
        {
            timer += Time.deltaTime;
            float progress = timer / totalWaitTime;

            // 从1 往 fadeStopAlpha 淡化，不会走到0完全透明
            float currentAlpha = Mathf.Lerp(1f, fadeStopAlpha, progress);
            bgPink.color = new Color(originColor.r, originColor.g, originColor.b, currentAlpha);

            yield return null;
        }
        // 3秒时间一到，不管现在透明度多少，直接跳转场景
        //SceneManager.LoadScene(targetScene);
    }
}
