using System.Collections.Generic;
using UnityEngine;

namespace PaoPao
{
    [CreateAssetMenu(fileName = "AppSetting", menuName = "PaoPao/AppSetting", order = 1)]
    public class AppSetting : ScriptableObject
    {

        public enum AppId
        {
            tt6fbe1903f1c6a6de07,//医院保卫战-KK澎*
            tt949fe2220b850d9a07,//
        }

        public bool IsAsync = false;



        public AppId appId = AppId.tt6fbe1903f1c6a6de07;


        public string gameName = "";



        public string gameResUrl = "";
        public string gameResVersion = "";
        public string statisticsAPI = "";

        static AppSetting instance;

        [HideInInspector]
        public List<Texture> replaceRes = new List<Texture>();
        public static AppSetting Instance
        {
            get
            {
                if (instance == null)
                {
                    Log.Debug("==Resources.Load<AppSetting>==");
                    instance = Resources.Load<AppSetting>("AppSetting");
                }
                return instance;
            }
        }
        public int SprId
        {
            get
            {
                return (int)appId;
            }
        }
        /// <summary>
        /// 推送需要
        /// https://developer.open-douyin.com/game/tt8fb9f90410b5e9f207/traffic-configuration/feed-entry?subTab=data-page&tab=revisit&triTab=1
        /// </summary>
        public string ContentID
        {
            get
            {
                return null;
            }
        }
        public string AppName
        {
            get
            {
                if (appId == AppId.tt6fbe1903f1c6a6de07)
                {
                    return "医院保卫战";
                }
                else if (appId == AppId.tt949fe2220b850d9a07)
                {
                    return "水果魔法屋";
                }
                return "";
            }
        }
        /// <summary>
        /// 插屏
        /// </summary>
        public string InterstitialAdId
        {
            get
            {
                if (appId == AppId.tt6fbe1903f1c6a6de07)
                {
                    return "9edf59b7847a2smi1g";
                }
                else if (appId == AppId.tt949fe2220b850d9a07)
                {
                    return "1fd39hb943jc5ehc9g";
                }
                return "";

            }
        }
        public string RewardedVideoAdId
        {
            get
            {
                if (appId == AppId.tt6fbe1903f1c6a6de07)
                {
                    return "b5jhcc9h66a627dh7g";
                }
                else if (appId == AppId.tt949fe2220b850d9a07)
                {
                    return "1ebpo3gr0582sr7xab";
                }
                return "";

            }
        }

        public string ShareTemplateId { get; set; }
    }
}