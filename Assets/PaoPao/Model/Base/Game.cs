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
        public void ShareDouyin()
        {
#if UNITY_EDITOR
            Debug.Log("抖音分享请在抖音真机中测试");
#else
            var data = new JsonData { ["title"] = "这条球路，你能接通吗", ["desc"] = "滑动木块，帮小球找到出口！" };
            string templateId = AppSetting.Instance.ShareTemplateId;
            if (!string.IsNullOrWhiteSpace(templateId)) data["templateId"] = templateId;
            TTSDK.TT.ShareAppMessage(data, null, null, null);
#endif
        }
        public const string GameSound = "GameSound";
        public const string VersionAd = "VersionAd";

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
        public bool AdVip = false;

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
        /// <summary>
        /// 启动参数中的巨量 clickid，由 Login() 初始化，供后续回传使用。
        /// </summary>
        public string ClickId { get; private set; }
        private bool launchParametersRead;
        private UniTaskCompletionSource<bool> login2Pending;
        private bool createStarted;

        private void CacheLaunchParameters()
        {
            if (launchParametersRead) return;
            var options = TTSDK.TT.GetLaunchOptionsSync();
            ClickId = options.Query != null && options.Query.TryGetValue("clickid", out var id)
                ? id : string.Empty;
            launchParametersRead = true;
        }
        public string SVip { get; private set; }
        public void CreateSVip()
        {
            Game.SetInt(Game.VersionAd, 1);

            // 获取appId
            //string appId = AppSetting.Instance.appId.ToString();

            //// 构建URL，添加appId参数
            //string url = $"{AppSetting.Instance.statisticsAPI}/miniGameSecretOpenId?appId={appId}&openId={OpenId}";
            //SendSVipRequest(url).Forget();
            //SVip = OpenId;
        }

        private async UniTask SendSVipRequest(string url)
        {
            try
            {
                using (var request = UnityWebRequest.Get(url))
                {
                    await request.SendWebRequest();
                }
            }
            catch (Exception ex)
            {
                Log.Error($"设置 SVip 请求失败: {ex.Message}");
            }
        }
        public async UniTask Create()
        {
            if (createStarted) return;
            createStarted = true;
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

                FetchAdConfig().Forget();
                // Login().Forget();
                Login2().Forget();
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
        /// 向巨量引擎回传转化事件。
        /// 该方法不会自动调用，由业务代码在合适的时机手动调用。
        /// 示例：Game.Scene.ReportGdtEvent("game_addiction").Forget();
        /// </summary>
        private const string FullStarRankZone = "full_stars";

        public async UniTask ShowDouyinLeaderboard(int highestLevel)
        {
            await initSdkCompletionSource.Task;
            if (!await Login2()) return;
            if (highestLevel > 0)
            {
                var done = new UniTaskCompletionSource();
                TTSDK.TT.SetImRankData(new JsonData
                {
                    ["dataType"] = 0,
                    ["value"] = highestLevel.ToString(),
                    ["priority"] = 0,
                    ["zoneId"] = FullStarRankZone
                }, (ok, message) => { if (!ok) Log.Error(message); done.TrySetResult(); });
                await done.Task;
            }
            TTSDK.TT.GetImRankList(new JsonData
            {
                ["dataType"] = 0,
                ["rankType"] = "all",
                ["relationType"] = "default",
                ["suffix"] = "关",
                ["rankTitle"] = "满星通过",
                ["zoneId"] = FullStarRankZone
            }, (ok, message) => { if (!ok) Log.Error(message); });
        }

        public async UniTask UploadHighestFullStarLevel(int highestLevel)
        {
            await initSdkCompletionSource.Task;
            if (highestLevel <= 0 || !await Login2()) return;
            TTSDK.TT.SetImRankData(new JsonData
            {
                ["dataType"] = 0,
                ["value"] = highestLevel.ToString(),
                ["priority"] = 0,
                ["zoneId"] = FullStarRankZone
            }, (ok, message) => { if (!ok) Log.Error(message); });
        }

        public async UniTask ReportGdtEvent(string eventType)
        {
            if (string.IsNullOrWhiteSpace(eventType))
            {
                Log.Error("巨量回传跳过：事件类型不能为空");
                return;
            }
            try
            {
                if (string.IsNullOrEmpty(ClickId))
                {
                    Log.Debug("巨量回传跳过：未获取到 clickid");
                    return;
                }

                var payload = new JObject
                {
                    ["event_type"] = eventType,
                    ["context"] = new JObject
                    {
                        ["ad"] = new JObject
                        {
                            ["callback"] = ClickId
                        }
                    },
                    ["timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                };

                using (var request = new UnityWebRequest(
                    "https://analytics.oceanengine.com/api/v2/conversion", "POST"))
                {
                    byte[] body = System.Text.Encoding.UTF8.GetBytes(payload.ToString(Formatting.None));
                    request.uploadHandler = new UploadHandlerRaw(body);
                    request.downloadHandler = new DownloadHandlerBuffer();
                    request.SetRequestHeader("Content-Type", "application/json");

                    try
                    {
                        await request.SendWebRequest();
                    }
                    finally
                    {
                        if (eventType == GameAddictionEvent)
                        {
                            Debug.Log($"[巨量关键行为] event_type={eventType}, HTTP={request.responseCode}, " +
                                $"result={request.result}, body={request.downloadHandler.text}, error={request.error}");
                        }
                    }

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        Log.Debug($"巨量回传成功：eventType={eventType}，响应={request.downloadHandler.text}");
                    }
                    else
                    {
                        Log.Error($"巨量回传失败：eventType={eventType}，错误={request.error}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"巨量回传异常：{ex.Message}");
            }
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
                ClickId = string.Empty;
                TTSDK.LaunchOption launchOption = TTSDK.TT.GetLaunchOptionsSync();
                if (launchOption.Query != null)
                {
                    Log.Debug("launchOption.Query", launchOption.Query);
                    foreach (KeyValuePair<string, string> kv in launchOption.Query)
                    {
                        if (kv.Key == "clickid")
                        {
                            ClickId = kv.Value;
                            break;
                        }
                    }
                }

                // 获取appId
                string appId = AppSetting.Instance.appId.ToString();
                string url = $"{AppSetting.Instance.statisticsAPI}/miniGameLogin?appId={appId}&clickid={ClickId}&platform=BYTEDANCE_GAME&code={code}&host={env.m_HostEnum}";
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
                            ReportGdtEvent("active").Forget();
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

        /// <summary>
        /// 使用新的 OpenID 接口登录，保留原 Login() 不变。
        /// </summary>
        public async UniTask<bool> Login2()
        {
            if (login2Pending != null) return await login2Pending.Task;
            var pending = new UniTaskCompletionSource<bool>();
            login2Pending = pending;
            bool success = false;
            try
            {
                string code = await GetCode();

                // 读取并保存启动参数中的 clickid
                CacheLaunchParameters();

                string appId = AppSetting.Instance.appId.ToString();
                var requestBody = new JObject
                {
                    ["appid"] = appId,
                    ["code"] = code
                };

                using (UnityWebRequest request = new UnityWebRequest(
                    $"{AppSetting.Instance.statisticsAPI.TrimEnd('/')}/api/mini/openid", "POST"))
                {
                    byte[] body = System.Text.Encoding.UTF8.GetBytes(requestBody.ToString(Formatting.None));
                    request.uploadHandler = new UploadHandlerRaw(body);
                    request.downloadHandler = new DownloadHandlerBuffer();
                    request.SetRequestHeader("Content-Type", "application/json");

                    await request.SendWebRequest();

                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        Log.Error($"Login2 请求失败: {request.error}");
                        return false;
                    }

                    string responseText = request.downloadHandler.text;
                    Log.Debug("Login2 响应", responseText);
                    JObject result = JsonConvert.DeserializeObject<JObject>(responseText);
                    string openId = result?["openid"]?.ToString();

                    if (string.IsNullOrEmpty(openId))
                    {
                        Log.Error("Login2 失败：响应中未找到 openid");
                        return false;
                    }

                    OpenId = openId;
                    SVip = OpenId;
                    success = true;
                    ReportGdtEvent("active").Forget();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Login2 失败: {ex.Message}");
                return false;
            }
            finally
            {
                login2Pending = null;
                pending.TrySetResult(success);
            }
        }


        private string rewardedId;
        private string remoteRewardedId;
        private string remoteInterstitialId;
        private string currentInterstitialId;
        private bool interstitialLoaded;
        private bool showInterstitialWhenLoaded;
        private int visibleAdTestPanels;

        public void SetAdTestPanelVisible(bool visible)
        {
            if (visible)
            {
                visibleAdTestPanels++;
                showInterstitialWhenLoaded = false;
            }
            else if (visibleAdTestPanels > 0)
            {
                visibleAdTestPanels--;
            }
        }

        private void InitRewardedAd(string videoAdId)
        {
            if (string.IsNullOrWhiteSpace(videoAdId)) return;
            if (ad1 != null && rewardedId == videoAdId) return;
            ad1?.Destroy();
            rewardedId = videoAdId;
            var param = new TTSDK.CreateRewardedVideoAdParam { AdUnitId = videoAdId };
            ad1 = TTSDK.TT.CreateRewardedVideoAd(param);
            ad1.OnClose += (ended, count) =>
            {

                Debug.Log($"激励视频关闭 ended: {ended}, count: {count}");

                if (ended)
                {
                    RecordRewardedAdCompletion();
                    Game.Scene.ReportGdtEvent("lt_roi").Forget();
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
                if (!requireAdCompletion &&
                    (env.m_HostEnum == TTSDK.HostEnum.Toutiao || env.m_HostEnum == TTSDK.HostEnum.ToutiaoLite))
                {
                    complete?.Invoke();
                }
                else
                {
                    fail?.Invoke();
                }
            };

        }

        private void InitInterstitialAd(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return;
            if (interstitialAd != null && currentInterstitialId == id) return;
            interstitialAd?.Destroy();
            currentInterstitialId = id;
            interstitialLoaded = false;
            interstitialAd = TTSDK.TT.CreateInterstitialAd(
                new TTSDK.CreateInterstitialAdParam { InterstitialAdId = id });
            var instance = interstitialAd;
            interstitialAd.OnLoad += () =>
            {
                if (interstitialAd != instance) return;
                interstitialLoaded = true;
                if (showInterstitialWhenLoaded)
                {
                    showInterstitialWhenLoaded = false;
                    if (!AdVip && visibleAdTestPanels == 0)
                        interstitialAd.Show();
                }
            };
            interstitialAd.OnError += (code, message) =>
            {
                if (interstitialAd != instance) return;
                interstitialLoaded = false;
                showInterstitialWhenLoaded = false;
                Log.Error($"插屏广告加载失败: {code} - {message}");
            };
        }

        private async UniTask FetchAdConfig()
        {
            try
            {
                string appId = UnityWebRequest.EscapeURL(AppSetting.Instance.appId.ToString());
                using (var request = UnityWebRequest.Get(
                    $"{AppSetting.Instance.statisticsAPI.TrimEnd('/')}/api/mini/ad-config?appid={appId}"))
                {
                    request.timeout = 60;
                    var operation = request.SendWebRequest();
                    await UniTask.WaitUntil(() => operation.isDone);
                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        Log.Error($"广告配置请求失败，使用默认广告ID: HTTP {request.responseCode}, {request.error}");
                        return;
                    }
                    var config = JObject.Parse(request.downloadHandler.text);
                    remoteRewardedId = config["rewarded_video_ad_id"]?.ToString();
                    remoteInterstitialId = config["interstitial_ad_id"]?.ToString();
                    InitRewardedAd(string.IsNullOrEmpty(remoteRewardedId)
                        ? AppSetting.Instance.RewardedVideoAdId : remoteRewardedId);
                    InitInterstitialAd(string.IsNullOrEmpty(remoteInterstitialId)
                        ? AppSetting.Instance.InterstitialAdId : remoteInterstitialId);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"广告配置请求失败或超时，使用默认广告ID: {ex.Message}");
            }
        }

        Action complete;
        Action fail;
        private const string AdCountDateKey = "AdCountDate";
        private const string RewardedAdCountKey = "RewardedAdCount";
        private const string RewardedAdCompletedCountKey = "RewardedAdCompletedCount";
        private const string InterstitialAdCountKey = "InterstitialAdCount";
        private const string GameAddictionEvent = "game_addiction";

        private void AddAdTriggerCount(bool interstitial)
        {
            EnsureAdCountDate();

            string countKey = interstitial ? InterstitialAdCountKey : RewardedAdCountKey;
            SetInt(countKey, GetInt(countKey) + 1);
            Save();
        }

        private void RecordRewardedAdCompletion()
        {
            EnsureAdCountDate();
            int completed = GetInt(RewardedAdCompletedCountKey) + 1;
            SetInt(RewardedAdCompletedCountKey, completed);
            Save();

            if (completed % 3 == 0)
                ReportGdtEvent(GameAddictionEvent).Forget();
        }

        public void RecordRewardedAdTrigger()
        {
            AddAdTriggerCount(false);
        }

        public void RecordInterstitialAdTrigger()
        {
            AddAdTriggerCount(true);
        }

        public int GetRewardedAdTriggerCount()
        {
            EnsureAdCountDate();
            return GetInt(RewardedAdCountKey);
        }

        public int GetRewardedAdCompletedCount()
        {
            EnsureAdCountDate();
            return GetInt(RewardedAdCompletedCountKey);
        }

        public int GetInterstitialAdTriggerCount()
        {
            EnsureAdCountDate();
            return GetInt(InterstitialAdCountKey);
        }

        private void EnsureAdCountDate()
        {
            string today = DateTime.Now.ToString("yyyyMMdd");
            if (GetString(AdCountDateKey) == today) return;
            SetString(AdCountDateKey, today);
            SetInt(RewardedAdCountKey, 0);
            SetInt(RewardedAdCompletedCountKey, 0);
            SetInt(InterstitialAdCountKey, 0);
            Save();
        }

        private bool requireAdCompletion;

        public void ShowAd(Action _complete, Action _fail = null, bool requireCompletedView = false)
        {
            if (AdVip && !requireCompletedView)
            {
                _complete?.Invoke();
                return;
            }

            requireAdCompletion = requireCompletedView;
            complete = _complete;
            fail = _fail;
            InitRewardedAd(string.IsNullOrEmpty(remoteRewardedId)
                ? AppSetting.Instance.RewardedVideoAdId : remoteRewardedId);
            if (ad1 == null)
            {
                fail?.Invoke();
                return;
            }
            RecordRewardedAdTrigger();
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
        public float adIntervalSecond = 31; // 30秒间隔
        public float lastInterstitialAdTime = 0;

        public bool IsSvip()
        {
            return Game.GetInt(Game.VersionAd, 0) == 1;
            // return string.IsNullOrEmpty(SVip) == false;
        }
        // 创建插屏广告
        public async UniTask ShowInterstitialAd()
        {
            if (AdVip || visibleAdTestPanels > 0)
            {
                return;
            }


            if ((Time.unscaledTime - Game.Scene.lastInterstitialAdTime) < Game.Scene.adIntervalSecond)
            {
                NoticeTextPanel.SetText($"插屏广告间隔时间还有:{(int)(Game.Scene.adIntervalSecond - (Time.unscaledTime - Game.Scene.lastInterstitialAdTime))}秒");
                return;
            }
            Game.Scene.adIntervalSecond = 61;//第二次要强制60秒
            Game.Scene.lastInterstitialAdTime = Time.unscaledTime; // 更新上次显示时间
            RecordInterstitialAdTrigger();

            showInterstitialWhenLoaded = true;
            InitInterstitialAd(string.IsNullOrEmpty(remoteInterstitialId)
                ? AppSetting.Instance.InterstitialAdId : remoteInterstitialId);
            if (interstitialLoaded)
            {
                showInterstitialWhenLoaded = false;
                interstitialAd.Show();
            }
            await UniTask.CompletedTask;
        }
        private async UniTask<string> SendWatchAdStatistics(bool isClick, bool isAbort = false, bool pullFail = false)
        {
            return null;//正常返回

            try
            {
                //这个会让没登录的人看不了广告,是否需要接入?
                if (string.IsNullOrEmpty(OpenId))
                {
                    Log.Debug("检查到openid是空的,进行登录操作");
                    // bool result = await Login();
                    bool result = await Login2();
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


        //【绑定UI按钮 OnClick】必须由用户点击触发！
        public void AddDesktop(Action _complete, Action _fail = null)
        {
            // 先查询是否已经添加过桌面图标
            TTSDK.TT.CheckShortcut((bool isExist) =>
            {
                Debug.Log("桌面快捷方式是否已存在：" + isExist);
                if (isExist)
                {
                    Debug.Log("已经添加到桌面，无需重复调用");
                    return;
                }
                // 唤起添加桌面弹窗
                TTSDK.TT.AddShortcut((bool success) =>
                {
                    if (success)
                    {
                        Debug.Log("✅ 添加桌面快捷方式成功");
                        // 这里可以发放奖励
                        _complete?.Invoke();
                    }
                    else
                    {
                        _fail?.Invoke();
                        Debug.Log("❌ 添加失败：用户拒绝 / 系统不支持 / IOS不支持");
                    }
                });
            });
        }

        //UI按钮绑定点击事件，必须【用户主动点击触发】，不能自动调用！
        public void OnShare()
        {
            JsonData shareJson = new JsonData();
            shareJson["title"] = "让你的朋友一起来吞噬一切吧";
            //拉起分享面板
            TTSDK.TT.ShareAppMessage(shareJson);

        }
    }

}


