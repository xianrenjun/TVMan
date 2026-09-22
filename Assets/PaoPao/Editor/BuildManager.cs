using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace PaoPao
{
    public class BuildManager : EditorWindow
    {
        private AppSetting appSetting;
        private string resourceVersion = "1.0.0";
        private string outputPath = "AssetBundles";
        private BuildTarget buildTarget = BuildTarget.StandaloneWindows64;
        private string previewUrl = "http://localhost"; // 新增：预览网址
        // 选项卡索引
        private int selectedTab = 0;
        private readonly string[] tabNames = { "AssetBundle打包", "程序打包" };

        // 所有设置都使用EditorPrefs保存为个人偏好
        private const string PREF_BUILD_TARGET = "BuildManager_BuildTarget";
        private const string PREF_RESOURCE_VERSION = "BuildManager_ResourceVersion";
        private const string PREF_BUNDLE_OUTPUT_PATH = "BuildManager_BundleOutputPath";
        private const string PREF_CLEAR_OLD_BUNDLES = "BuildManager_ClearOldBundles";
        private const string PREF_SELECTED_TAB = "BuildManager_SelectedTab";
        private const string PREF_PREVIEW_URL = "BuildManager_PreviewUrl"; // 新增：预览网址配置



        [MenuItem("PaoPao/打包管理器")]
        public static void ShowWindow()
        {
            GetWindow<BuildManager>("打包管理器");
        }

        private void OnEnable()
        {
            LoadSettings();
        }

        private void OnDisable()
        {
            SaveAllPreferences();
        }

        private void LoadSettings()
        {
            // 从EditorPrefs加载所有个人偏好设置
            buildTarget = (BuildTarget)EditorPrefs.GetInt(PREF_BUILD_TARGET, (int)BuildTarget.StandaloneWindows64);
            resourceVersion = EditorPrefs.GetString(PREF_RESOURCE_VERSION, "1.0.0");
            outputPath = EditorPrefs.GetString(PREF_BUNDLE_OUTPUT_PATH, "AssetBundles");
            selectedTab = EditorPrefs.GetInt(PREF_SELECTED_TAB, 0);
            previewUrl = EditorPrefs.GetString(PREF_PREVIEW_URL, "http://localhost"); // 新增：加载预览网址

            // 仍然加载AppConfig以备其他用途
            LoadAppConfig();
        }

        private void SaveAllPreferences()
        {
            EditorPrefs.SetInt(PREF_BUILD_TARGET, (int)buildTarget);
            EditorPrefs.SetString(PREF_RESOURCE_VERSION, resourceVersion);
            EditorPrefs.SetString(PREF_BUNDLE_OUTPUT_PATH, outputPath);
            EditorPrefs.SetInt(PREF_SELECTED_TAB, selectedTab);
            EditorPrefs.SetString(PREF_PREVIEW_URL, previewUrl); // 新增：保存预览网址
        }

        private void LoadAppConfig()
        {
            // 查找AppConfig资源
            string[] guids = AssetDatabase.FindAssets("t:AppSetting");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                appSetting = AssetDatabase.LoadAssetAtPath<AppSetting>(path);
            }
        }

        private void OnGUI()
        {
            GUILayout.Label("打包管理器", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // 选项卡
            int newSelectedTab = GUILayout.Toolbar(selectedTab, tabNames);
            if (newSelectedTab != selectedTab)
            {
                selectedTab = newSelectedTab;
                EditorPrefs.SetInt(PREF_SELECTED_TAB, selectedTab);
            }

            EditorGUILayout.Space();

            switch (selectedTab)
            {
                case 0:
                    DrawAssetBundleTab();
                    break;
                case 1:
                    DrawGameBuildTab();
                    break;
            }
        }

        private void DrawAssetBundleTab()
        {
            GUILayout.Label("AssetBundle打包设置", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // 资源版本号设置 - 个人偏好
            string newResourceVersion = EditorGUILayout.TextField("资源版本号:", resourceVersion);
            if (newResourceVersion != resourceVersion)
            {
                resourceVersion = newResourceVersion;
                EditorPrefs.SetString(PREF_RESOURCE_VERSION, resourceVersion);
            }

            // 打包路径设置 - 个人偏好
            EditorGUILayout.BeginHorizontal();
            string newBundleOutputPath = EditorGUILayout.TextField("打包输出路径:", outputPath);
            if (newBundleOutputPath != outputPath)
            {
                outputPath = newBundleOutputPath;
                EditorPrefs.SetString(PREF_BUNDLE_OUTPUT_PATH, outputPath);
            }

            if (GUILayout.Button("选择路径", GUILayout.Width(80)))
            {
                string selectedPath = EditorUtility.OpenFolderPanel("选择AssetBundle输出路径", outputPath, "");
                if (!string.IsNullOrEmpty(selectedPath))
                {
                    outputPath = selectedPath;
                    EditorPrefs.SetString(PREF_BUNDLE_OUTPUT_PATH, outputPath);
                }
            }
            if (GUILayout.Button("打开", GUILayout.Width(60)))
            {
                if (!string.IsNullOrEmpty(outputPath) && Directory.Exists(outputPath))
                {
                    EditorUtility.RevealInFinder(outputPath);
                }
                else
                {
                    EditorUtility.DisplayDialog("提示", "路径不存在或为空！", "确定");
                }
            }
            EditorGUILayout.EndHorizontal();


            // 目标平台选择 - 个人偏好
            BuildTarget newBuildTarget = (BuildTarget)EditorGUILayout.EnumPopup("目标平台:", buildTarget);
            if (newBuildTarget != buildTarget)
            {
                buildTarget = newBuildTarget;
                EditorPrefs.SetInt(PREF_BUILD_TARGET, (int)buildTarget);
            }

            EditorGUILayout.Space();

            // 打包按钮
            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("开始打包AssetBundle", GUILayout.Height(40)))
            {
                BuildAssetBundles(resourceVersion);
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.Space();

            // 显示当前设置信息
            EditorGUILayout.LabelField("当前设置信息:", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"版本号: {resourceVersion} (个人偏好)");
            EditorGUILayout.LabelField($"输出路径: {GetFullOutputPath()} (个人偏好)");
            EditorGUILayout.LabelField($"目标平台: {buildTarget} (个人偏好)");
        }

        private void DrawGameBuildTab()
        {
            GUILayout.Label("程序打包设置", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // 显示当前平台
            BuildTarget currentBuildTarget = EditorUserBuildSettings.activeBuildTarget;
            EditorGUILayout.LabelField("当前平台:", currentBuildTarget.ToString());

            // 显示场景信息
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            if (scenes.Length > 0 && !string.IsNullOrEmpty(scenes[0].path))
            {
                EditorGUILayout.LabelField("打包场景:", Path.GetFileName(scenes[0].path));
                EditorGUILayout.LabelField("场景路径:", scenes[0].path);
            }
            else
            {
                EditorGUILayout.HelpBox("Build Settings中没有场景！请先添加场景到Build Settings中。", MessageType.Warning);
            }

            // 显示输出路径
            string buildPath = Path.Combine(Application.dataPath, "..", "Build");
            string fileName = GetBuildFileName(currentBuildTarget);
            string fullBuildPath = Path.Combine(buildPath, fileName);
            EditorGUILayout.LabelField("输出路径:", fullBuildPath);

            EditorGUILayout.Space();

            // 新增：预览网址配置
            string newPreviewUrl = EditorGUILayout.TextField("预览网址:", previewUrl);
            if (newPreviewUrl != previewUrl)
            {
                previewUrl = newPreviewUrl;
                EditorPrefs.SetString(PREF_PREVIEW_URL, previewUrl);
            }

            EditorGUILayout.Space();

            // 打包按钮
            GUI.backgroundColor = Color.cyan;
            if (GUILayout.Button("开始打包程序", GUILayout.Height(40)))
            {
                BuildGame();
            }
            GUI.backgroundColor = Color.white;
        }

        private string GetFullOutputPath()
        {
            return Path.Combine(outputPath, $"{buildTarget}/" + resourceVersion);
        }

        void GenerateVersionInfo(string path, string version)
        {
            VersionInfo versionInfo = new VersionInfo();

            DirectoryInfo dir = new DirectoryInfo(path);
            var allFiles = dir.GetFiles();
            var files = allFiles.Where(file => Path.GetExtension(file.Name) != ".json");
            foreach (FileInfo file in files)
            {
                FileVersionInfo info = new FileVersionInfo();
                info.File = file.Name;
                info.Size = file.Length;
                info.MD5 = MD5Helper.FileMD5(file.FullName);
                info.MD5 = info.MD5.Substring(info.MD5.Length - 5);
                versionInfo.FileInfoDict.Add(file.Name, info);
            }

            versionInfo.EndInit(version);

            Log.Debug("hash:", versionInfo.Hash);

            string jsonString = JsonConvert.SerializeObject(versionInfo, Formatting.Indented);
            File.WriteAllText($"{path}/Version-{version}.json", jsonString);
        }

        private void BuildAssetBundles(string resourceVersion)
        {
            string outputPath = GetFullOutputPath();

            // 创建输出目录
            if (!Directory.Exists(outputPath))
            {
                Directory.CreateDirectory(outputPath);
            }

            // 开始打包
            Debug.Log($"开始打包AssetBundle到: {outputPath}");

            try
            {
                AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
                    outputPath,
                    BuildAssetBundleOptions.None,
                    buildTarget
                );

                // 检查打包结果
                if (manifest != null)
                {
                    Debug.Log($"AssetBundle打包完成! 输出路径: {outputPath}");
                    GenerateVersionInfo(outputPath, resourceVersion);
                }
                else
                {
                    Debug.LogError("AssetBundle打包失败! 请检查Console窗口查看详细错误信息。");
                    EditorUtility.DisplayDialog("打包失败", "AssetBundle打包失败!\n请检查Console窗口查看详细错误信息。", "确定");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"AssetBundle打包过程中发生异常: {e.Message}");
                EditorUtility.DisplayDialog("打包异常", $"AssetBundle打包过程中发生异常:\n{e.Message}", "确定");
            }
        }

        // 从GameBuilder合并过来的功能
        private void BuildGame()
        {
            // 获取当前平台
            BuildTarget buildTarget = EditorUserBuildSettings.activeBuildTarget;

            // 获取Build Settings中的第一个场景
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            if (scenes.Length == 0)
            {
                Debug.LogError("Build Settings中没有场景！请先添加场景到Build Settings中。");
                EditorUtility.DisplayDialog("打包失败", "Build Settings中没有场景！\n请先添加场景到Build Settings中。", "确定");
                return;
            }

            string firstScenePath = scenes[0].path;
            if (string.IsNullOrEmpty(firstScenePath))
            {
                Debug.LogError("第一个场景路径为空！");
                EditorUtility.DisplayDialog("打包失败", "第一个场景路径为空！", "确定");
                return;
            }

            // 设置输出路径为Build文件夹
            string buildPath = Path.Combine(Application.dataPath, "..", "Build");

            // 根据平台设置文件名和扩展名
            string fileName = GetBuildFileName(buildTarget);
            string fullBuildPath = Path.Combine(buildPath, fileName);

            // 创建Build目录
            if (!Directory.Exists(buildPath))
            {
                Directory.CreateDirectory(buildPath);
            }

            Debug.Log($"开始打包程序到: {fullBuildPath}");
            Debug.Log($"打包场景: {firstScenePath}");
            Debug.Log($"目标平台: {buildTarget}");

            try
            {
                // 构建选项
                BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
                {
                    scenes = new[] { firstScenePath }, // 只打包第一个场景
                    locationPathName = fullBuildPath,
                    target = buildTarget,
                    options = BuildOptions.None
                };

                // 开始打包
                var report = BuildPipeline.BuildPlayer(buildPlayerOptions);

                // 检查打包结果
                if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
                {
                    Debug.Log($"程序打包完成！输出路径: {fullBuildPath}");

                    // 直接打开预览网址，不显示对话框
                    if (!string.IsNullOrEmpty(previewUrl))
                    {
                        Application.OpenURL(previewUrl);
                        Debug.Log($"已打开预览网址: {previewUrl}");
                    }
                }
                else
                {
                    Debug.LogError($"程序打包失败！结果: {report.summary.result}");
                    EditorUtility.DisplayDialog("打包失败",
                        $"程序打包失败！\n结果: {report.summary.result}\n请检查Console窗口查看详细错误信息。",
                        "确定");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"程序打包过程中发生异常: {e.Message}");
                EditorUtility.DisplayDialog("打包异常",
                    $"程序打包过程中发生异常:\n{e.Message}",
                    "确定");
            }
        }

        private static string GetBuildFileName(BuildTarget buildTarget)
        {
            switch (buildTarget)
            {
                case BuildTarget.StandaloneWindows:
                case BuildTarget.StandaloneWindows64:
                    return "Game.exe";
                case BuildTarget.StandaloneOSX:
                    return "Game.app";
                case BuildTarget.StandaloneLinux64:
                    return "Game";
                case BuildTarget.WebGL:
                    return "WebGL";
                case BuildTarget.Android:
                    return "Game.apk";
                case BuildTarget.iOS:
                    return "iOS";
                default:
                    return "Game";
            }
        }
    }
}