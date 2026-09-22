using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PaoPao.Editor
{
    public class ReferenceFinderWindow : EditorWindow
    {
        private Object targetAsset;
        private List<string> references = new List<string>();
        private Vector2 scrollPos;
        private bool isSearching = false;

        [MenuItem("PaoPao/资源引用查找器")]
        public static void ShowWindow()
        {
            GetWindow<ReferenceFinderWindow>("资源引用查找器");
        }

        private void OnGUI()
        {
            GUILayout.Label("资源引用查找器", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();
            targetAsset = EditorGUILayout.ObjectField("要查找的资源:", targetAsset, typeof(Object), false);
            if (GUILayout.Button("查找引用", GUILayout.Width(100)))
            {
                FindReferences();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            if (isSearching)
            {
                EditorGUILayout.HelpBox("正在深度搜索中，请稍候...", MessageType.Info);
            }

            if (references.Count > 0)
            {
                GUILayout.Label($"找到 {references.Count} 处引用:", EditorStyles.label);
                scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
                foreach (var path in references)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField(path, EditorStyles.wordWrappedLabel);
                    if (GUILayout.Button("选中", GUILayout.Width(50)))
                    {
                        var obj = AssetDatabase.LoadAssetAtPath<Object>(path);
                        Selection.activeObject = obj;
                        EditorGUIUtility.PingObject(obj);
                    }
                    EditorGUILayout.EndHorizontal();
                }
                EditorGUILayout.EndScrollView();
            }
            else if (targetAsset != null && !isSearching)
            {
                EditorGUILayout.HelpBox("未找到任何引用。注意：如果资源是在代码中通过路径动态加载的（如 Resources.Load），此工具可能无法检测到。", MessageType.None);
            }
        }

        private void FindReferences()
        {
            if (targetAsset == null)
            {
                EditorUtility.DisplayDialog("提示", "请先拖入要查找的资源！", "确定");
                return;
            }

            references.Clear();
            isSearching = true;

            string targetGuid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(targetAsset));
            string[] allAssetPaths = AssetDatabase.GetAllAssetPaths();
            
            int count = 0;
            foreach (string path in allAssetPaths)
            {
                count++;
                if (EditorUtility.DisplayCancelableProgressBar("查找引用", $"正在检查 ({count}/{allAssetPaths.Length}): {path}", (float)count / allAssetPaths.Length))
                {
                    break;
                }

                // 只检查文本类型的资源（prefab, unity, asset, mat, controller等）
                if (path.EndsWith(".prefab") || path.EndsWith(".unity") || path.EndsWith(".asset") || 
                    path.EndsWith(".mat") || path.EndsWith(".controller") || path.EndsWith(".anim"))
                {
                    string content = File.ReadAllText(path);
                    if (content.Contains(targetGuid))
                    {
                        references.Add(path);
                    }
                }
            }

            EditorUtility.ClearProgressBar();
            isSearching = false;
        }
    }
}
