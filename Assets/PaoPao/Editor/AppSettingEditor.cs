using UnityEngine;
using UnityEditor;
using PaoPao;
using TTSDK.Tool;
using System.Collections.Generic;
using System.IO;

[CustomEditor(typeof(AppSetting))]
public class AppSettingEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // 获取当前编辑的AppSetting对象
        AppSetting appSetting = (AppSetting)target;
        serializedObject.Update();

        bool appIdChanged = false;

        // Draw properties manually to intercept appId change
        SerializedProperty iterator = serializedObject.GetIterator();
        bool enterChildren = true;
        while (iterator.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (iterator.name == "m_Script")
            {
                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.PropertyField(iterator, true);
                }
                continue;
            }

            if (iterator.name == "appId")
            {
                EditorGUI.BeginChangeCheck();
                EditorGUILayout.PropertyField(iterator, true);
                if (EditorGUI.EndChangeCheck())
                {
                    appIdChanged = true;
                }
            }
            else
            {
                EditorGUILayout.PropertyField(iterator, true);
            }
        }

        // 显示 replaceRes
        EditorGUILayout.PropertyField(serializedObject.FindProperty("replaceRes"), true);

        serializedObject.ApplyModifiedProperties();

        if (appIdChanged)
        {
            ReplaceRes();
            // 顺便赋值到剪贴板
            string appIdString = appSetting.appId.ToString();
            EditorGUIUtility.systemCopyBuffer = appIdString;
            ShowNotification(new GUIContent("AppId已同步到抖音sdk!"));
            Debug.Log("AppId已同步到抖音sdk: " + appIdString);

            // 同步到 StarkBuilderSetting.asset
            var starkSettings = StarkBuilderSettings.LoadSettings();
            if (starkSettings != null)
            {
                starkSettings.appId = appIdString;
                starkSettings.Save();
                Debug.Log("StarkBuilderSetting.asset 已同步 AppId: " + appIdString);
            }
        }

        string rootPath = "Assets/PaoPao/_ReplaceRes";
        string appIdStr = appSetting.appId.ToString();
        string appIdFolder = rootPath + "/" + appIdStr;
        bool hasAppIdFolder = AssetDatabase.IsValidFolder(appIdFolder);

        if (hasAppIdFolder)
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("换皮", GUILayout.Height(30)))
            {
                ReplaceRes();
            }
            if (GUILayout.Button("打开皮肤文件夹", GUILayout.Height(30)))
            {
                string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", appIdFolder));
                System.Diagnostics.Process.Start("explorer.exe", fullPath.Replace("/", "\\"));
            }
            EditorGUILayout.EndHorizontal();
        }

        // 添加一条分割线
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("AppName", appSetting.AppName);


        // 添加一个按钮，点击后将appId转为字符串并复制到剪贴板
        if (GUILayout.Button("复制AppId到剪贴板", GUILayout.Height(30)))
        {
            // 将appId转为字符串
            string appIdString = appSetting.appId.ToString();

            // 复制到剪贴板
            EditorGUIUtility.systemCopyBuffer = appIdString;

            // 显示提示信息
            Debug.Log("AppId已复制到剪贴板: " + appIdString);

            // 在编辑器中显示通知
            ShowNotification(new GUIContent("AppId已复制到剪贴板!"));

        }


    }

    // 在编辑器中显示通知
    private void ShowNotification(GUIContent content)
    {
        // 获取当前活动的编辑器窗口
        EditorWindow window = EditorWindow.focusedWindow;
        if (window != null)
        {
            window.ShowNotification(content);
        }
    }

    public static void CreateAllAppIdFolders()
    {
        string rootPath = "Assets/PaoPao/_ReplaceRes";
        if (!AssetDatabase.IsValidFolder(rootPath))
        {
            AssetDatabase.CreateFolder("Assets/PaoPao", "_ReplaceRes");
        }

        bool changed = false;
        foreach (AppSetting.AppId appId in System.Enum.GetValues(typeof(AppSetting.AppId)))
        {
            string appIdStr = appId.ToString();
            string folderPath = rootPath + "/" + appIdStr;
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                AssetDatabase.CreateFolder(rootPath, appIdStr);
                Debug.Log($"Created folder: {folderPath}");
                changed = true;
            }
        }

        if (changed)
        {
            AssetDatabase.Refresh();
        }
    }



    public void ReplaceRes()
    {
        AppSetting appSetting = (AppSetting)target;
        string appIdStr = appSetting.appId.ToString();
        string rootPath = "Assets/PaoPao/_ReplaceRes";

        string appIdFolder = rootPath + "/" + appIdStr;
        string defaultFolder = rootPath + "/default";

        // 确保根目录存在
        if (!AssetDatabase.IsValidFolder(rootPath))
        {
            AssetDatabase.CreateFolder("Assets/PaoPao", "_ReplaceRes");
        }

        bool hasAppIdFolder = AssetDatabase.IsValidFolder(appIdFolder);
        bool hasDefaultFolder = AssetDatabase.IsValidFolder(defaultFolder);

        if (!hasAppIdFolder && !hasDefaultFolder)
        {
            // 如果两个文件夹都不存在，则默认创建 appId 对应的文件夹
            AssetDatabase.CreateFolder(rootPath, appIdStr);
            AssetDatabase.Refresh();
            hasAppIdFolder = true;
            Debug.Log($"自动创建了缺失的资源替换文件夹: {appIdFolder}");
        }

        Debug.Log($"ReplaceRes Start. AppIdFolder: {appIdFolder}, DefaultFolder: {defaultFolder}");

        var replacedAssetPaths = new HashSet<string>();

        if (appSetting.replaceRes != null)
        {
            for (int i = 0; i < appSetting.replaceRes.Count; i++)
            {
                Texture targetTex = appSetting.replaceRes[i];
                if (targetTex == null)
                {
                    continue;
                }

                string targetAssetPath = AssetDatabase.GetAssetPath(targetTex);
                string texName = targetTex.name;

                string sourceAssetPath = null;

                // 1. Try to find in AppId folder
                if (hasAppIdFolder)
                {
                    sourceAssetPath = FindTexturePath(texName, appIdFolder);
                }

                // 2. If not found, try to find in Default folder
                if (string.IsNullOrEmpty(sourceAssetPath) && hasDefaultFolder)
                {
                    sourceAssetPath = FindTexturePath(texName, defaultFolder);
                }

                if (!string.IsNullOrEmpty(sourceAssetPath))
                {
                    // Perform the file copy
                    string fullSourcePath = Path.Combine(Path.GetDirectoryName(Application.dataPath), sourceAssetPath);
                    string fullTargetPath = Path.Combine(Path.GetDirectoryName(Application.dataPath), targetAssetPath);

                    try
                    {
                        File.Copy(fullSourcePath, fullTargetPath, true);
                        Debug.Log($"Replaced file content: {targetAssetPath} with content from {sourceAssetPath}");
                        replacedAssetPaths.Add(targetAssetPath);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Failed to copy file from {fullSourcePath} to {fullTargetPath}: {e.Message}");
                    }
                }
                else
                {
                    // Debug.LogWarning($"Could not find replacement for {texName}");
                }
            }
        }

        if (replacedAssetPaths.Count > 0)
        {
            // 文件覆盖后逐张强制导入，避免仅 Refresh 时继续使用旧的贴图缓存。
            foreach (string assetPath in replacedAssetPaths)
            {
                try
                {
                    AssetDatabase.ImportAsset(assetPath,
                        ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Failed to reimport replaced texture {assetPath}: {e.Message}");
                }
            }
            AssetDatabase.Refresh();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            Debug.Log($"ReplaceRes complete. Reimported {replacedAssetPaths.Count} replaced textures and refreshed assets.");
        }
    }

    private string FindTexturePath(string texName, string folderPath)
    {
        string[] guids = AssetDatabase.FindAssets(texName + " t:Texture", new string[] { folderPath });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string fileName = Path.GetFileNameWithoutExtension(path);
            if (fileName == texName)
            {
                return path;
            }
        }
        return null;
    }
}
