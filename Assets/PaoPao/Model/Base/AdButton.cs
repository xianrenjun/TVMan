using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using TTSDK;
using UnityEngine;


namespace PaoPao
{

    /// <summary>
    /// https://developer.open-douyin.com/docs/resource/zh-CN/mini-game/develop/guide/game-engine/rd-to-SCgame/unity-game-access/starksdk-migration-guide#3084671e
    /// </summary>
    public class AdButton : MonoBehaviour
    {
        public bool InterstitialAd = false;
        public void OnClick()
        {
            if (InterstitialAd)
            {
                Game.Scene.ShowInterstitialAd().Forget();
            }
            else
            {
                Game.Scene.ShowAd(() =>
                {

                });
            }
        }
        public void ReviveSucceed(bool isComplete)
        {

        }
    }
}