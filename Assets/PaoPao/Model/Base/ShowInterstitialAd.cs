using Cysharp.Threading.Tasks;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;


namespace PaoPao
{
    public class ShowInterstitialAd : MonoBehaviour
    {
        [SerializeField]
        Canvas canvas;
        void Start()
        {
            UpdateSecond().Forget();
        }
        async UniTask UpdateSecond()
        {
            while (true)
            {
                bool sucess = true;
                if (canvas != null && !canvas.enabled)
                {
                    sucess = false;
                }
                if (!gameObject.activeInHierarchy)
                {
                    sucess = false;
                }
                if (sucess)
                {
                    if ((Time.unscaledTime - Game.Scene.lastInterstitialAdTime) >= Game.Scene.adIntervalSecond)
                    {
                        await Game.Scene.ShowInterstitialAd();
                    }
                }
                await UniTask.Delay(200, cancellationToken: this.GetCancellationTokenOnDestroy());
            }

        }
    }

}
