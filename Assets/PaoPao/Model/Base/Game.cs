using System;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.Networking;
using Cysharp.Threading.Tasks;
using TTSDK.UNBridgeLib.LitJson;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
namespace PaoPao
{

    public class Game : Entity
    {
        public const string GameSound = "GameSound";

        static Game scene = null;
        public static Game Scene
        {
            get
            {
                if (scene == null)
                {
                    ComponentSystem.Add(typeof(Game).Assembly);
                    scene = GameObject.FindObjectOfType<Game>();
                    if (scene == null)
                    {
                        GameObject gameObject = new GameObject("Game");

                        scene = gameObject.AddComponent<Game>();
                    }
                    UnityEngine.Object.DontDestroyOnLoad(scene.gameObject);
                }
                return scene;
            }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Spawn()
        {
            Log.Debug("==Game:Spawn==");
            _ = Scene;
        }
        public static ComponentSystem ComponentSystem => ComponentSystem.Instance;


        TTSDK.TTRewardedVideoAd ad1;
        TTSDK.TTInterstitialAd interstitialAd; // 添加插屏广告实例

        ResourcesComponent resourcesComponent;
        private void Awake()
        {
            if (!string.IsNullOrEmpty(AppSetting.Instance.gameResUrl))
            {
                resourcesComponent = AddComponent<ResourcesComponent, string, string, string>(AppSetting.Instance.gameName, AppSetting.Instance.gameResUrl, AppSetting.Instance.gameResVersion);
            }
            Create().Forget();
            GameObject noticeTextPanelPrefab = Resources.Load<GameObject>("NoticeTextPanel");
            var NoticeTextPanel = GameObject.Instantiate(noticeTextPanelPrefab);
            NoticeTextPanel.transform.SetParent(transform);

            gameObject.AddComponent<ModuleManager>();
        }
        public bool IsSidebar { get; private set; }
        public bool IsFeedSubscribe { get; private set; }

        UniTaskCompletionSource initSdkCompletionSource = new UniTaskCompletionSource();

        public bool DouyinSideAward = false;

        public TTSDK.ContainerEnv env;
        public string OpenId { get; private set; }
        public string SVip { get; private set; }
        public void CreateSVip()
        {
            // 获取appId
            string appId = AppSetting.Instance.appId.ToString();

            // 构建URL，添加appId参数
            string url = $"{AppSetting.Instance.statisticsAPI}/miniGameSecretOpenId?appId={appId}&openId={OpenId}";
            UnityWebRequest.Get(url).SendWebRequest();
            SVip = OpenId;
        }
        public async UniTask Create()
        {
            try
            {
                TTSDK.TT.InitSDK((code, env) =>
                {
                    this.env = env;
                    Debug.Log("Unity message init sdk callback");
                    Debug.Log("Unity message code: " + code);
                    Debug.Log("Unity message GameAppId: " + env.GameAppId);
                    Debug.Log("Unity message HostEnum: " + env.m_HostEnum);
                    Debug.Log("Unity message m_LaunchFromEnum: " + env.m_LaunchFromEnum);
                    Debug.Log("Unity message GetContainerRuntime: " + env.GetContainerRuntime());
                    Debug.Log("Unity message GetVersionType: " + env.GetVersionType());
                    Debug.Log("Unity message GetLaunchFromStr: " + env.GetLaunchFromStr());
                    Debug.Log("Unity message GetQueryFromScheme: " + env.GetQueryFromScheme());
                    Debug.Log("Unity message GetLocation: " + env.GetLocation());
                    Debug.Log("Unity message GetLaunchFrom: " + env.GetLaunchFrom());
                    Debug.Log("Unity message GetLaunchOptionsSync: " + env.GetLaunchOptionsSync());


                    if (env.GetLaunchFromStr() == "021036" && env.GetLaunchFrom() == "homepage" && env.GetLocation() == "sidebar_card")
                    {
                        IsSidebar = true;
                    }
                    else
                    {
                        Debug.Log($"env.GetLaunchFromStr() == \"021036\":{env.GetLaunchFromStr() == "021036"} ");
                        Debug.Log($"env.GetLaunchFrom() == \"homepage\": {env.GetLaunchFrom() == "homepage"}");
                        Debug.Log($"env.GetLocation() == \"sidebar_card\": {env.GetLocation() == "sidebar_card"}");
                    }
                    initSdkCompletionSource.TrySetResult(); // 完成
                });
                await initSdkCompletionSource.Task;
                GetUpdate();

                if (resourcesComponent)
                {
                    await resourcesComponent.InitManifest();
                }

                string videoAdId = AppSetting.Instance.RewardedVideoAdId;
                var param = new TTSDK.CreateRewardedVideoAdParam { AdUnitId = videoAdId };
                ad1 = TTSDK.TT.CreateRewardedVideoAd(param);
                ad1.OnClose += (ended, count) =>
                {

                    Debug.Log($"激励视频关闭 ended: {ended}, count: {count}");

                    if (ended)
                    {
                        SendWatchAdStatistics(false).Forget();
                        complete?.Invoke();
                    }
                    else
                    {
                        SendWatchAdStatistics(false, true).Forget();
                        fail?.Invoke();
                    }
                };
                ad1.OnError += (errorCode, errorMessage) =>
                {
                    SendWatchAdStatistics(false, false, true).Forget();
                    Debug.Log($"激励视频错误 errorCode: {errorCode}");
                    //https://developer.open-douyin.com/docs/resource/zh-CN/mini-game/develop/api/ads/rewarded-video-ad/rewarded-video-ad-on-error#c4bb4064
                    //内部错误
                    if (env.m_HostEnum == TTSDK.HostEnum.Toutiao || env.m_HostEnum == TTSDK.HostEnum.ToutiaoLite)
                    {
                        complete?.Invoke();
                    }
                    else
                    {
                        fail.Invoke();
                    }
                };
                Login().Forget();
                lastInterstitialAdTime = Time.unscaledTime;

                //IsFeedSubscribe = await CheckFeedSubscribeStatus();
                //Log.Debug("IsFeedSubscribe", IsFeedSubscribe);
                //OnFeedStatusChange();
                //ReportTest();
            }
            catch (System.Exception e)
            {
                Log.Error(e);
            }
        }

        /// <summary>
        /// https://developer.open-douyin.com/docs/resource/zh-CN/mini-game/develop/api/c-api/open-ability/data-analysis
        /// 接入「上报加载完成时机」API能力，游戏客户端完成对应就绪场景加载完成后，需调用「上报加载完成时机」API 进行加载完成事件上报，否则游戏不会在用户的抖音推荐流中展示。
        /// </summary>
        void ReportTest()
        {
            var param = new JsonData();
            int id = 7001;
            long time = 100;
            param["sceneId"] = id;
            param["costTime"] = time;
            TTSDK.TT.ReportScene(param, (res) =>
            {
                Debug.Log($"success:{res.ToJson()}");
            }, (code, msg) =>
            {
                Debug.LogError($"fail: code:{code},msg:{msg}");
            }, () =>
            {
                Debug.Log($"completed!");
            });
        }

        /// <summary>
        /// https://developer.open-douyin.com/docs/resource/zh-CN/mini-game/develop/api/javascript-api/open-capacity/feed-subscribe/request-feed-subscribe
        /// 向用户请求授权，允许游戏在满足一定的条件后出现在 Feed 流中
        /// </summary>
        public async UniTask<bool> RequestFeedSubscribe()
        {
            var contentIDs = JsonData.NewJsonArray();
            contentIDs.Add(AppSetting.Instance.ContentID);
            var data = new JsonData
            {
                ["scene"] = 1,
                ["contentIDs"] = contentIDs,
                ["type"] = "play"
            };
            UniTaskCompletionSource<bool> uniTaskCompletionSource = new UniTaskCompletionSource<bool>();
            TTSDK.TT.RequestFeedSubscribe(data, (res) =>
            {


                Debug.Log($"RequestFeedSubscribe 成功:{res.ToJson()}");

                if (((System.Collections.IDictionary)res).Contains("success"))
                {
                    uniTaskCompletionSource.TrySetResult((bool)res["success"]);
                }
                else
                {
                    uniTaskCompletionSource.TrySetResult(false);
                }
            }, (errNo, errMsg) =>
            {
                Log.Debug("RequestFeedSubscribe 失败", errNo, errMsg);
                uniTaskCompletionSource.TrySetResult(false);
            });
            return await uniTaskCompletionSource.Task;
        }

        /// <summary>
        /// https://developer.open-douyin.com/docs/resource/zh-CN/mini-game/develop/api/javascript-api/open-capacity/feed-subscribe/check-feed-subscribe-status
        /// 该模块为直玩能力相关。向用户请求授权允许游戏在满足一定的条件后出现在 Feed 流中和查询用户的授权情况。
        /// </summary>
        async UniTask<bool> CheckFeedSubscribeStatus()
        {

            var data = new JsonData
            {
                ["scene"] = 1,
                ["type"] = "play"
            };

            UniTaskCompletionSource<bool> uniTaskCompletionSource = new UniTaskCompletionSource<bool>();
            TTSDK.TT.CheckFeedSubscribeStatus(data, (res) =>
            {
                Debug.Log($"CheckFeedSubscribeStatus 成功:{res.ToJson()}");

                if (((System.Collections.IDictionary)res).Contains("status"))
                {
                    uniTaskCompletionSource.TrySetResult((bool)res["status"]);
                }
                else
                {
                    uniTaskCompletionSource.TrySetResult(false);
                }

            }, (errNo, errMsg) =>
            {
                Log.Debug("CheckFeedSubscribeStatus 失败", errNo, errMsg);
                uniTaskCompletionSource.TrySetResult(false);

            });

            return await uniTaskCompletionSource.Task;
        }

        private void OnFeedStatusChangeCallback(TTSDK.OnFeedStatusChangeResult result)
        {
            Debug.Log($"OnFeedStatusChangeCallback, Type -->{result.Type.ToString()}");
        }
        /// <summary>
        /// 添加直玩场景内外流的切换的监听。
        /// </summary>
        private void OnFeedStatusChange()
        {
            TTSDK.TT.OnFeedStatusChange(OnFeedStatusChangeCallback);
        }

        /// <summary>
        /// 查询更新
        /// </summary>
        void GetUpdate()
        {
            var updateManager = TTSDK.TT.GetUpdateManager();
            if (Application.isEditor == false)
            {
                updateManager.OnUpdateReady(() =>
                {
                    TTSDK.ApplyUpdateParams applyUpdateParams = new TTSDK.ApplyUpdateParams();
                    applyUpdateParams.Success = (TTSDK.ApplyUpdateSuccessResult result) =>
                    {
                        Log.Debug("OnApplyUpdateSuccessCallback", result);
                    };
                    applyUpdateParams.Fail = (TTSDK.ApplyUpdateFailResult result) =>
                    {
                        Log.Debug("OnApplyUpdateFailCallback", result);
                    };
                    applyUpdateParams.Complete = () =>
                    {
                        Log.Debug("OnApplyUpdateCompleteCallback");
                    };
                    //// 新的版本已经下载好，调用 applyUpdate 应用新版本并重启
                    updateManager.ApplyUpdate(applyUpdateParams);
                });
            }
        }
        async UniTask<string> GetCode()
        {
            UniTaskCompletionSource<string> tcs = new UniTaskCompletionSource<string>();
            TTSDK.TT.Login((code, anonymousCode, isLogin) =>
            {
                tcs.TrySetResult(code);
            }, (msg) =>
            {
                tcs.TrySetException(new Exception(msg));
            });
            return await tcs.Task;
        }
        async UniTask<bool> Login()
        {
            try
            {
                string code = await GetCode();
                string clickid = "";
                TTSDK.LaunchOption launchOption = TTSDK.TT.GetLaunchOptionsSync();
                if (launchOption.Query != null)
                {
                    Log.Debug("launchOption.Query", launchOption.Query);
                    foreach (KeyValuePair<string, string> kv in launchOption.Query)
                    {
                        if (kv.Key == "clickid")
                        {
                            clickid = kv.Value;
                            break;
                        }
                    }
                }

                // 获取appId
                string appId = AppSetting.Instance.appId.ToString();
                string url = $"{AppSetting.Instance.statisticsAPI}/miniGameLogin?appId={appId}&clickid={clickid}&platform=BYTEDANCE_GAME&code={code}&host={env.m_HostEnum}";
                using (UnityWebRequest request = UnityWebRequest.Get(url))
                {
                    // 发送请求并等待响应
                    await request.SendWebRequest();

                    // 检查请求结果
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Log.Debug("登录请求发送成功");
                        string responseText = request.downloadHandler.text;
                        Log.Debug("responseText", responseText);
                        JObject result = JsonConvert.DeserializeObject<JObject>(responseText);
                        if ((int)result["code"] == 1)
                        {
                            OpenId = (string)result["data"]["openId"];
                            SVip = result["data"]["svip"]?.ToString();
                            return true;
                        }
                    }
                    else
                    {
                        Log.Error($"登录请求失败: {request.error}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"登录失败: ", ex.Message);
            }
            return false;
        }

        Action complete;
        Action fail;
        public void ShowAd(Action _complete, Action _fail = null)
        {
            complete = _complete;
            fail = _fail;
            ad1.Show();
            SendWatchAdStatistics(true).ContinueWith(msg =>
            {
                if (!string.IsNullOrEmpty(msg))
                {
                    NoticeTextPanel.SetText(msg);
                    fail?.Invoke();
                }
            }).Forget();
        }
        public void NavigateToScene(Action complete)
        {
            var data = new JsonData
            {
                ["scene"] = "sidebar",
            };
            TTSDK.TT.NavigateToScene(data, () =>
            {
                Game.SetInt("DouyinSideAward", 1);

                Log.Debug("navigate to scene success");
            }, () =>
            {
                Log.Debug("navigate to scene complete");

                complete?.Invoke();
            }, (code, msg) =>
            {

                Log.Debug("navigate to scene fail: ", code, msg);
            });
        }
        public float adIntervalSecond = 30; // 30秒间隔
        public float lastInterstitialAdTime = 0;

        public bool IsSvip()
        {
            return string.IsNullOrEmpty(SVip) == false;
        }
        // 创建插屏广告
        public async UniTask ShowInterstitialAd()
        {
            if ((Time.unscaledTime - Game.Scene.lastInterstitialAdTime) < Game.Scene.adIntervalSecond)
            {
                NoticeTextPanel.SetText($"插屏广告间隔时间还有:{(int)(Game.Scene.adIntervalSecond - (Time.unscaledTime - Game.Scene.lastInterstitialAdTime))}秒");
                return;
            }
            Game.Scene.adIntervalSecond = 60;//第二次要强制60秒
            Game.Scene.lastInterstitialAdTime = Time.unscaledTime; // 更新上次显示时间

            UniTaskCompletionSource tcs = new UniTaskCompletionSource();
            try
            {
                // 获取插屏广告ID
                string interstitialAdId = AppSetting.Instance.InterstitialAdId;

                if (string.IsNullOrEmpty(interstitialAdId))
                {
                    Log.Error("插屏广告ID未配置");
                    return;
                }

                // 如果已有插屏广告实例，先销毁
                if (interstitialAd != null)
                {
                    interstitialAd.Destroy();
                    interstitialAd = null;
                }

                // 创建插屏广告参数
                var param = new TTSDK.CreateInterstitialAdParam
                {
                    InterstitialAdId = interstitialAdId
                };

                // 创建插屏广告
                interstitialAd = TTSDK.TT.CreateInterstitialAd(param);

                // 设置事件监听
                interstitialAd.OnLoad += () =>
                {
                    interstitialAd.Show();
                    Log.Debug("插屏广告加载成功");
                    tcs.TrySetResult();
                };

                interstitialAd.OnError += (errorCode, errorMessage) =>
                {
                    Log.Error($"插屏广告加载失败: {errorCode} - {errorMessage}");
                    tcs.TrySetException(new Exception(errorMessage));
                };

                interstitialAd.OnClose += () =>
                {
                    Log.Debug("插屏广告被关闭");

                };
                await tcs.Task;

                Log.Debug("插屏广告已创建并准备就绪");
            }
            catch (System.Exception e)
            {
                Log.Error($"创建插屏广告时出错: {e.Message}");
            }
        }
        private async UniTask<string> SendWatchAdStatistics(bool isClick, bool isAbort = false, bool pullFail = false)
        {
            try
            {
                //这个会让没登录的人看不了广告,是否需要接入?
                if (string.IsNullOrEmpty(OpenId))
                {
                    Log.Debug("检查到openid是空的,进行登录操作");
                    bool result = await Login();
                    if (!result)
                    {
                        return "广告请求失败";
                    }
                }
                // 获取appId
                string appId = AppSetting.Instance.appId.ToString();

                // 构建URL，添加appId参数
                string url = $"{AppSetting.Instance.statisticsAPI}/watchAd?appId={appId}&isClick={isClick}&isAbort={isAbort}&pullFail={pullFail}&platform=BYTEDANCE_GAME&openId={OpenId}";
                // 创建GET请求
                using (UnityWebRequest request = UnityWebRequest.Get(url))
                {
                    // 发送请求并等待响应
                    await request.SendWebRequest();

                    // 检查请求结果
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        string responseText = request.downloadHandler.text;
                        Log.Debug("统计请求发送成功", responseText);
                        // 获取并打印服务器返回的数据
                        if (!string.IsNullOrEmpty(responseText))
                        {
                            JObject result = JsonConvert.DeserializeObject<JObject>(responseText);
                            //因为secretopenid的限制,导致失败
                            if ((int)result["code"] == 0)
                            {
                                return (string)result["msg"];
                            }
                            else
                            {
                                return null;//正常返回
                            }
                        }
                    }
                    else
                    {
                        Log.Error($"统计请求失败: {request.error}");
                    }
                }
            }
            catch (System.Exception e)
            {
                Log.Error($"发送统计请求时出错: {e.Message}");
            }
            return "请求广告失败";
        }



        public static void SetInt(string key, int value)
        {

            TTSDK.TT.PlayerPrefs.SetInt(key, value);
        }
        public static int GetInt(string key, int defaultValue = 0)
        {
            return TTSDK.TT.PlayerPrefs.GetInt(key, defaultValue);
        }
        public static void SetFloat(string key, float value)
        {
            TTSDK.TT.PlayerPrefs.SetFloat(key, value);
        }
        public static float GetFloat(string key, float defaultValue = 0)
        {
            return TTSDK.TT.PlayerPrefs.GetFloat(key, defaultValue);
        }
        public static void SetString(string key, string value)
        {

            TTSDK.TT.PlayerPrefs.SetString(key, value);
        }
        public static string GetString(string key, string defaultValue = "")
        {
            return TTSDK.TT.PlayerPrefs.GetString(key, defaultValue);
        }
        public static void Save()
        {
            TTSDK.TT.PlayerPrefs.Save();
        }
        public static bool HasKey(string dataName)
        {
            return TTSDK.TT.PlayerPrefs.HasKey(dataName);
        }
        public static void DeleteKey(string dataName)
        {
            TTSDK.TT.PlayerPrefs.DeleteKey(dataName);
        }
    }

}


