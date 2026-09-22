using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;


#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;


namespace PaoPao
{

    public static class ResourcesComponentSystem
    {

        public class ResourcesComponentAwakeSystem : IAwake<ResourcesComponent, string, string, string>
        {
            public void Awake(ResourcesComponent self, string gameName, string gameResUrl, string gameResVersion)
            {
                self.gameResUrl = gameResUrl;
                self.gameResVersion = gameResVersion;
                self.gameName = gameName;

            }
        }

        static async UniTask<string> GetUrl(this ResourcesComponent self, string assetBundleName)
        {
            if (self.files.Count == 0)
            {

                var versionFile = $"{self.gameResUrl}/{self.gameName}/{self.gameResVersion}/Version-{self.gameResVersion}.json?t={System.Environment.TickCount}";
                try
                {
                    using (UnityWebRequest request = UnityWebRequest.Get(versionFile))
                    {
                        await request.SendWebRequest();

                        if (request.result == UnityWebRequest.Result.Success)
                        {
                            string jsonResponse = request.downloadHandler.text;

                            self.versionInfo = JsonConvert.DeserializeObject<VersionInfo>(jsonResponse);
                            self.files = self.versionInfo.FileInfoDict;
                        }
                        else
                        {
                            Log.Error("versionFile", versionFile);
                            Log.Error($"访问VersionInfo失败: {request.error}");
                        }
                    }
                }
                catch (Exception e)
                {
                    Log.Error("versionFile", versionFile);
                    Log.Error($"访问VersionInfo异常: {e.Message}");
                }


            }
            if (self.files.ContainsKey(assetBundleName))
            {
                assetBundleName += "?v=" + self.files[assetBundleName].MD5;
            }
            string url = $"{self.gameResUrl}/{self.gameName}/{self.gameResVersion}/{assetBundleName}";
            return url;
        }

        public static string[] GetDependencies(this ResourcesComponent self, string assetBundleName)
        {
            string[] dependencies = new string[0];
            if (self.DependenciesCache.TryGetValue(assetBundleName, out dependencies))
            {
                return dependencies;
            }
            if (!Define.IsAsync)
            {
#if UNITY_EDITOR
                dependencies = AssetDatabase.GetAssetBundleDependencies(assetBundleName, true);
#endif
            }
            else
            {
                dependencies = self.AssetBundleManifestObject.GetAllDependencies(assetBundleName);
            }
            self.DependenciesCache.Add(assetBundleName, dependencies);
            return dependencies;
        }
        public static float GetLoadingProgress(this ResourcesComponent self, string assetBundleName)
        {
            assetBundleName = assetBundleName.BundleNameToLower();
            if (self.LoadingBundles.TryGetValue(assetBundleName, out var loadingInfo))
            {
                return loadingInfo.WebRequest.downloadProgress;
            }
            else
            {
                Log.Debug("loadingBundles hasn't", assetBundleName);
            }
            return 0;
        }

        public static string[] GetSortedDependencies(this ResourcesComponent self, string assetBundleName)
        {
            Dictionary<string, int> info = new Dictionary<string, int>();
            List<string> parents = new List<string>();
            self.CollectDependencies(parents, assetBundleName, info);
            string[] ss = info.OrderBy(x => x.Value).Select(x => x.Key).ToArray();
            return ss;
        }
        public static void CollectDependencies(this ResourcesComponent self, List<string> parents, string assetBundleName, Dictionary<string, int> info)
        {
            parents.Add(assetBundleName);
            string[] deps = self.GetDependencies(assetBundleName);
            foreach (string parent in parents)
            {
                if (!info.ContainsKey(parent))
                {
                    info[parent] = 0;
                }
                info[parent] += deps.Length;
            }


            foreach (string dep in deps)
            {
                if (parents.Contains(dep))
                {
                    throw new System.Exception($"包有循环依赖，请重新标记: {assetBundleName} {dep}");
                }
                self.CollectDependencies(parents, dep, info);
            }
            parents.RemoveAt(parents.Count - 1);
        }
        public static bool TryGetPrefab(this ResourcesComponent self, string assetBundleName, string assetName, out UnityEngine.Object resource)
        {
            resource = null;
            assetBundleName = assetBundleName.BundleNameToLower();
            if (self.ResourceMap.TryGetValue(assetBundleName, out ABInfo hyperABInfo))
            {
                resource = hyperABInfo.asset[assetName];
                return true;
            }
            return false;
        }
        public static bool TryGetPrefab(this ResourcesComponent self, string assetBundleName, out UnityEngine.Object resource)
        {
            return self.TryGetPrefab(assetBundleName, assetBundleName, out resource);
        }
        /// <summary>
        /// 下载并且加载到内存,没什么事情就不要调用
        /// 重复调用的话引用加1
        /// </summary>
        /// <param name="assetName"></param>
        /// <returns></returns>
        public static async UniTask<T> GetPrefab<T>(this ResourcesComponent self, string assetName) where T : UnityEngine.Object
        {
            return await self.GetPrefab<T>(assetName, assetName);
        }
        public static async UniTask<T> GetPrefab<T>(this ResourcesComponent self, string assetBundleName, string assetName) where T : UnityEngine.Object
        {
            assetBundleName = assetBundleName.BundleNameToLower();
            if (self.ResourceMap.TryGetValue(assetBundleName, out ABInfo hyperABInfo))
            {
                return hyperABInfo.asset[assetName] as T;
            }

            if (!Define.IsAsync)
            {
#if UNITY_EDITOR
                string[] realPath = null;
                realPath = AssetDatabase.GetAssetPathsFromAssetBundle(assetBundleName);
                if (!self.ResourceMap.ContainsKey(assetBundleName))
                {
                    Log.Debug($"{assetBundleName}加载");
                    var abinfo = new ABInfo();
                    abinfo.refSrc.Add(assetBundleName);
                    self.ResourceMap.Add(assetBundleName, abinfo);
                }

                foreach (string s in realPath)
                {
                    string asset_name = Path.GetFileNameWithoutExtension(s);
                    UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(s);

                    if (asset.GetType() == typeof(UnityEditor.SceneAsset))
                    {
                        Log.Error($"{assetBundleName}请调用LoadScene接口");
                    }
                    else
                    {
                        self.ResourceMap[assetBundleName].asset.Add(assetName, asset);
                    }
                }
                if (self.ResourceMap.TryGetValue(assetBundleName, out hyperABInfo))
                {
                    hyperABInfo.asset.TryGetValue(assetName, out UnityEngine.Object asset);
                    return asset as T;
                }
                else
                {
                    Log.Error($"{assetBundleName} load fail.");
                    return null;
                }
#else
                Log.Error("非Editor必须设置Define.IsAsync为true");
                return null;
#endif
            }

            string[] dependencies = self.GetSortedDependencies(assetBundleName);
            // 按顺序下载所有依赖
            foreach (string dependency in dependencies)
            {
                await self.DownlLoadAssetBundleWithProgress(dependency, assetBundleName);
            }


            if (self.ResourceMap.TryGetValue(assetBundleName, out hyperABInfo))
            {
                if (hyperABInfo.assetBundle.isStreamedSceneAssetBundle)
                {
                    Log.Error("请调用LoadScene接口");
                }
                hyperABInfo.asset.TryGetValue(assetName, out UnityEngine.Object asset);
                return asset as T;
            }
            else
            {
                Log.Error($"{assetBundleName} load fail.");
                return null;
            }
        }


        /// <summary>
        /// 下载bundle后,就会切换场景 (支持进度回调)
        /// </summary>
        /// <param name="self"></param>
        /// <param name="assetBundleName"></param>
        /// <param name="onProgress">进度回调，参数为0-1的进度值</param>
        /// <returns></returns>
        public static async UniTask LoadScene(this ResourcesComponent self, string assetBundleName, System.Action<float> onProgress = null)
        {
            assetBundleName = assetBundleName.BundleNameToLower();
            if (!Define.IsAsync)
            {
#if UNITY_EDITOR
                // Editor模式下的处理保持不变
                string[] realPath = null;
                realPath = AssetDatabase.GetAssetPathsFromAssetBundle(assetBundleName);
                if (!self.ResourceMap.ContainsKey(assetBundleName))
                {
                    Log.Debug($"{assetBundleName}加载");
                    var abinfo = new ABInfo();
                    abinfo.refSrc.Add(assetBundleName);
                    self.ResourceMap.Add(assetBundleName, abinfo);
                }

                foreach (string s in realPath)
                {
                    string asset_name = Path.GetFileNameWithoutExtension(s);
                    UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(s);

                    if (asset.GetType() == typeof(UnityEditor.SceneAsset))
                    {
                        onProgress?.Invoke(0.5f); // 开始加载场景

                        UnityEngine.SceneManagement.LoadSceneParameters loadSceneParameters = new UnityEngine.SceneManagement.LoadSceneParameters();
                        loadSceneParameters.loadSceneMode = UnityEngine.SceneManagement.LoadSceneMode.Additive;
                        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(s, loadSceneParameters);

                        var tcs = new UniTaskCompletionSource();

                        void OnSceneLoadedLocal(Scene scene, LoadSceneMode mode)
                        {
                            SceneManager.sceneLoaded -= OnSceneLoadedLocal;
                            onProgress?.Invoke(1.0f); // 场景加载完成
                            tcs.TrySetResult();
                        }

                        SceneManager.sceneLoaded += OnSceneLoadedLocal;
                        await tcs.Task;
                    }
                    else
                    {
                        Log.Error($"{assetBundleName}并不是场景资源");
                    }
                }
                return;
#else
                Log.Error("非Editor必须设置Define.IsAsync为true");
                return;
#endif
            }

            string[] dependencies = self.GetSortedDependencies(assetBundleName);
            float totalSteps = dependencies.Length + 1; // 依赖下载 + 场景加载
            float currentStep = 0;

            // 按顺序下载所有依赖
            foreach (string dependency in dependencies)
            {
                await self.DownlLoadAssetBundleWithProgress(dependency, assetBundleName, (progress) =>
                {
                    float overallProgress = (currentStep + progress) / totalSteps;
                    onProgress?.Invoke(overallProgress);
                });
                currentStep++;
                onProgress?.Invoke(currentStep / totalSteps);
            }

            if (self.ResourceMap.TryGetValue(assetBundleName, out ABInfo hyperABInfo))
            {
                var assetBundle = hyperABInfo.assetBundle;
                string[] scenePaths = assetBundle.GetAllScenePaths();
                if (scenePaths.Length == 0)
                {
                    Log.Error("AssetBundle 中没有包含任何场景!");
                    return;
                }
                if (scenePaths.Length > 1)
                {
                    Log.Error("AssetBundle 中不支持多个场景!");
                }
                string sceneToLoad = scenePaths[0];
                string assetName = Path.GetFileNameWithoutExtension(sceneToLoad);

                // 加载场景并监听进度
                var asyncOperation = SceneManager.LoadSceneAsync(sceneToLoad, LoadSceneMode.Additive);
                asyncOperation.allowSceneActivation = false;
                while (!asyncOperation.isDone)
                {
                    float sceneProgress = asyncOperation.progress;
                    if (sceneProgress >= 0.9f)
                    {
                        asyncOperation.allowSceneActivation = true;
                    }
                    float overallProgress = (currentStep + sceneProgress) / totalSteps;
                    onProgress?.Invoke(overallProgress);
                    await UniTask.Yield();
                }

                onProgress?.Invoke(1.0f); // 确保最终进度为100%
            }
        }

        /// <summary>
        /// 下载并加载依赖,和加载到内存 (支持进度回调)
        /// </summary>
        /// <param name="self"></param>
        /// <param name="assetBundleName"></param>
        /// <param name="reason"></param>
        /// <param name="onProgress">进度回调</param>
        /// <returns></returns>
        public static async UniTask DownlLoadAssetBundleWithProgress(this ResourcesComponent self, string assetBundleName, string reason, System.Action<float> onProgress = null)
        {
            assetBundleName = assetBundleName.BundleNameToLower();

            if (self.ResourceMap.ContainsKey(assetBundleName))
            {
                self.ResourceMap[assetBundleName].refSrc.Add(reason);
                onProgress?.Invoke(1.0f);
                return;
            }

            if (self.LoadingBundles.TryGetValue(assetBundleName, out var loadingInfo))
            {
                // 监听已有下载的进度
                while (!loadingInfo.WebRequest.isDone)
                {
                    onProgress?.Invoke(loadingInfo.WebRequest.downloadProgress);
                    await UniTask.Yield();
                }
                await loadingInfo.TaskSource.Task;
                self.ResourceMap[assetBundleName].refSrc.Add(reason);
                onProgress?.Invoke(1.0f);
                return;
            }

            UniTaskCompletionSource tcs = new UniTaskCompletionSource();
            string url = await self.GetUrl(assetBundleName);
            UnityWebRequest request = UnityWebRequest.Get(url);
            self.LoadingBundles[assetBundleName] = new LoadingBundleInfo(tcs, request);

            try
            {
                var webRequestTask = request.SendWebRequest();

                // 监听下载进度
                while (!webRequestTask.isDone)
                {
                    onProgress?.Invoke(request.downloadProgress);
                    await UniTask.Yield();
                }

                byte[] data = request.downloadHandler.data;
                request.Dispose();
                self.LoadingBundles.Remove(assetBundleName);


                Log.Debug($"{assetBundleName}加载");
                var assetBundle = AssetBundle.LoadFromMemory(data);
                var abinfo = new ABInfo();
                abinfo.refSrc.Add(reason);
                self.ResourceMap.Add(assetBundleName, abinfo);
                self.ResourceMap[assetBundleName].assetBundle = assetBundle;

                if (!assetBundle.isStreamedSceneAssetBundle)
                {
                    var req = assetBundle.LoadAllAssetsAsync();
                    await req.ToUniTask();
                    UnityEngine.Object[] assets = req.allAssets;

                    foreach (UnityEngine.Object asset in assets)
                    {
                        self.ResourceMap[assetBundleName].asset.Add(asset.name, asset);
                    }
                }
                tcs.TrySetResult();
                onProgress?.Invoke(1.0f);
            }
            catch (System.Exception ex)
            {
                Log.Error($"下载资源包失败: {assetBundleName} 地址: {url} 错误: {ex.Message}");
                request.Dispose();
                tcs.TrySetResult();
                self.LoadingBundles.Remove(assetBundleName);
            }
        }

        public static async UniTask InitManifest(this ResourcesComponent self)
        {
            if (Define.IsAsync)
            {
                if (self.AssetBundleManifestObject == null)
                {
                    string assetName = "AssetBundleManifest";
                    string assetBundleName = self.gameResVersion.BundleNameToLower();
                    await self.DownlLoadAssetBundleWithProgress(assetBundleName, "InitManifest");

                    if (self.ResourceMap.TryGetValue(assetBundleName, out ABInfo hyperABInfo))
                    {
                        hyperABInfo.asset.TryGetValue(assetName, out UnityEngine.Object asset);
                        self.AssetBundleManifestObject = asset as AssetBundleManifest;
                    }
                    else
                    {
                        Log.Error("assetBundleManifestObject load fail.");
                    }
                }
                else
                {
                    Log.Error("assetBundleManifestObject is not null");
                }
            }


        }

        public static void UnloadBundle(this ResourcesComponent self, string assetBundleName)
        {
            assetBundleName = assetBundleName.BundleNameToLower();


            if (!Define.IsAsync)
            {
#if UNITY_EDITOR
                var res = self.ResourceMap[assetBundleName];
                res.asset.Clear();
                self.ResourceMap.Remove(assetBundleName);
                return;
#else
                Log.Error("非Editor必须设置Define.IsAsync为true");
                return;
#endif

            }

            string[] dependencies = self.GetSortedDependencies(assetBundleName);
            foreach (string dependency in dependencies)
            {
                if (self.ResourceMap.ContainsKey(dependency))
                {
                    var res = self.ResourceMap[dependency];
                    if (!res.refSrc.Contains(assetBundleName))
                    {
                        //猜测,这种情况不知道如何出现,如果出现要查找原因
                        Log.Error($"资源卸载失败,{assetBundleName}并没引用");
                    }
                    res.refSrc.Remove(assetBundleName);
                    if (res.refSrc.Count <= 0)
                    {
                        Log.Debug($"{dependency}卸载");
                        res.asset.Clear();
                        self.ResourceMap.Remove(dependency);
                        res.assetBundle.Unload(true);
                    }
                    else
                    {
                        //Log.Debug($"{dependency}引用减1,目前为{res.refCount}");
                    }
                }
                else
                {
                    Log.Error($"{dependency}还没加载");
                }
            }
        }



        [JsBridgeStaticMethod]

        public static void Dump(this ResourcesComponent self)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var abInfo in self.ResourceMap)
            {
                sb.Append($"{{{abInfo.Key}:{Dumper.DumpAsString(abInfo.Value.refSrc)}}}");
            }
            Log.Debug(sb.ToString());
        }
    }

}


