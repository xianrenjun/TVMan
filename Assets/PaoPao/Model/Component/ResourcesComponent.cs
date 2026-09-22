




using Cysharp.Threading.Tasks;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Networking;

namespace PaoPao
{
    public class ABInfo
    {
        public AssetBundle assetBundle;
        /// <summary>
        /// 被记录谁使用
        /// </summary>
        public List<string> refSrc = new List<string>();
        public Dictionary<string, UnityEngine.Object> asset = new Dictionary<string, UnityEngine.Object>();
    }



    public static class AssetBundleHelper
    {
        public static readonly Dictionary<string, string> BundleNameToLowerDict = new Dictionary<string, string>();
        public static string BundleNameToLower(this string value)
        {
            string result;
            if (BundleNameToLowerDict.TryGetValue(value, out result))
            {
                return result;
            }

            result = value.ToLower();
            BundleNameToLowerDict[value] = result;
            return result;
        }
    }

    public class LoadingBundleInfo
    {
        public UniTaskCompletionSource TaskSource;
        public UnityWebRequest WebRequest;

        public LoadingBundleInfo(UniTaskCompletionSource taskSource, UnityWebRequest webRequest)
        {
            TaskSource = taskSource;
            WebRequest = webRequest;
        }
    }
    /// <summary>
    /// 为了碎片化资源,一个bundle对应一个资源
    /// 
    /// 解决 正在加载scene(引用font) 同时加载font,结果 font引用为2
    /// </summary>
    public class ResourcesComponent : Entity
    {

        // 缓存包依赖，不用每次计算
        public Dictionary<string, string[]> DependenciesCache { get; set; } = new Dictionary<string, string[]>();

        public AssetBundleManifest AssetBundleManifestObject { get; set; }

        //public MultiValueDictionary<UnityEngine.Object> resourceMap = new MultiValueDictionary<UnityEngine.Object>();
        public Dictionary<string, ABInfo> ResourceMap { get; set; } = new Dictionary<string, ABInfo>();

        // 修改现有的 loadingBundles 字典定义
        public Dictionary<string, LoadingBundleInfo> LoadingBundles { get; set; } = new Dictionary<string, LoadingBundleInfo>();

        public VersionInfo versionInfo { get; set; }
        public Dictionary<string, FileVersionInfo> files { get; set; }
        public string gameResUrl { get; set; }
        public string gameResVersion { get; set; }
        public string gameName { get; set; }

    }
}

