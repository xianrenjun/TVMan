using System.Collections.Generic;
using UnityEngine;

namespace PaoPao
{
    [CreateAssetMenu(fileName = "AppSetting", menuName = "PaoPao/AppSetting", order = 1)]
    public class AppSetting : ScriptableObject
    {

        public enum AppId
        {
            ttebda9d6775a257e907,//滚球跑酷-KK李*晶
            tt949fe2220b850d9a07,//
        }

        public bool IsAsync = false;



        public AppId appId = AppId.ttebda9d6775a257e907;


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
                if (appId == AppId.ttebda9d6775a257e907)
                {
                    return "滚球跑酷";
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
                if (appId == AppId.ttebda9d6775a257e907)
                {
                    return "jo3hiek8p4d8c9b1e9";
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
                if (appId == AppId.ttebda9d6775a257e907)
                {
                    return "3k5j97nc229eaa70de";
                }
                else if (appId == AppId.tt949fe2220b850d9a07)
                {
                    return "1ebpo3gr0582sr7xab";
                }
                return "";

            }
        }

    }
}