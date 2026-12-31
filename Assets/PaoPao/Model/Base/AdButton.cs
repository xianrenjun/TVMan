using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;


namespace PaoPao
{

    /// <summary>
    /// https://developer.open-douyin.com/docs/resource/zh-CN/mini-game/develop/guide/game-engine/rd-to-SCgame/unity-game-access/starksdk-migration-guide#3084671e
    /// </summary>
    public class AdButton : MonoBehaviour
    {
        private const float RewardedAdIntervalSeconds = 45f;
        private static float nextRewardedAdTime;
        public static int RewardedAdRemainingSeconds => 0;
          //  Mathf.Max(0, Mathf.CeilToInt(nextRewardedAdTime - Time.realtimeSinceStartup));

        public bool InterstitialAd = false;
        public Text adStateTxt;

        public void OnClick()
        {
            var game = Game.Scene;
            if (InterstitialAd)
            {
                game.ShowInterstitialAd().Forget();
                return;
            }

            //暂时不要限制
            //int remainingSeconds = RewardedAdRemainingSeconds;
            //if (remainingSeconds > 0)
            //{
            //    NoticeTextPanel.SetText($"请等待 {remainingSeconds} 秒后再观看激励广告");
            //    return;
            //}

            if (game.AdVip) return;

            nextRewardedAdTime = Time.realtimeSinceStartup + RewardedAdIntervalSeconds;
            game.ShowAd(null, requireCompletedView: true);
        }

        public void OnChangeAdVIP()
        {
            Game.Scene.AdVip = !Game.Scene.AdVip;
            if (adStateTxt)
            {
                adStateTxt.text = Game.Scene.AdVip ? "已关闭" : "已开启";
            }
        }
    }
}
