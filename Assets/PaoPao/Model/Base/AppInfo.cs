using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PaoPao
{

    public class AppInfo : MonoBehaviour
    {
        public static AppInfo Instance { get; private set; }

        public string gameResUrl;
        public string gameResVersion;
        public string appVersion;
        public string channel;
        /// <summary>
        /// 通过 appInfo 判断是否开启打印
        /// </summary>
        public bool openLog = false;
        private void Awake()
        {
            Instance = this;
        }

        //public async UniTask<string> GetGameResUrl()
        //{

        //}

    }
}


