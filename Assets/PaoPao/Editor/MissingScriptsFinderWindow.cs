using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace PaoPao.Editor
{
    public class MissingScriptsFinderWindow : EditorWindow
    {
        private GameObject targetRoot;
        private List<MissingScriptResult> results = new List<MissingScriptResult>();
        private Vector2 scrollPos;
        private bool isSearching = false;

        private class MissingScriptResult
        {
            public GameObject gameObject;
            public int missingCount;
        }

        [MenuItem("PaoPao/丢失脚本查找器")]
        public static void ShowWindow()
        {
            GetWindow<MissingScriptsFinderWindow>("丢失脚本查找器");
        }

        private void OnGUI()
        {
            GUILayout.Label("丢失脚本查找器", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();
            targetRoot = (GameObject)EditorGUILayout.ObjectField("要查找的根对象:", targetRoot, typeof(GameObject), true);
            if (GUILayout.Button("查找丢失脚本", GUILayout.Width(120)))
            {
                FindMissingScripts();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            if (isSearching)
            {
                EditorGUILayout.HelpBox("正在扫描中，请稍候...", MessageType.Info);
            }

            if (results.Count > 0)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label($"找到 {results.Count} 个物体包含丢失脚本:", EditorStyles.label);
                if (GUILayout.Button("一键移除所有丢失脚本", GUILayout.Width(150)))
                {
                    if (EditorUtility.DisplayDialog("警告", "确定要移除所有找到的丢失脚本吗？此操作无法撤销。", "确定", "取消"))
                    {
                        RemoveAllMissingScripts();
                    }
                }
                EditorGUILayout.EndHorizontal();

                scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
                foreach (var result in results)
                {
                    EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                    
                    EditorGUILayout.BeginVertical();
                    EditorGUILayout.ObjectField("物体:", result.gameObject, typeof(GameObject), true);
                    EditorGUILayout.LabelField($"丢失脚本数量: {result.missingCount}", EditorStyles.boldLabel);
                    EditorGUILayout.EndVertical();

                    EditorGUILayout.BeginVertical(GUILayout.Width(60));
                    if (GUILayout.Button("选中", GUILayout.Height(25)))
                    {
                        Selection.activeGameObject = result.gameObject;
                        EditorGUIUtility.PingObject(result.gameObject);
                    }
                    if (GUILayout.Button("移除", GUILayout.Height(25)))
                    {
                        RemoveMissingScriptsFromObject(result.gameObject);
                        FindMissingScripts(); // 重新查找以刷新列表
                        GUIUtility.ExitGUI();
                    }
                    EditorGUILayout.EndVertical();

                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.Space(2);
                }
                EditorGUILayout.EndScrollView();
            }
            else if (targetRoot != null && !isSearching)
            {
                EditorGUILayout.HelpBox("未发现丢失脚本。", MessageType.Info);
            }
            else if (targetRoot == null)
            {
                EditorGUILayout.HelpBox("请拖入场景中的 GameObject 或 Prefab 以开始查找。", MessageType.None);
            }
        }

        private void FindMissingScripts()
        {
            if (targetRoot == null)
            {
                EditorUtility.DisplayDialog("提示", "请先选择要查找的根对象！", "确定");
                return;
            }

            results.Clear();
            isSearching = true;

            // 获取所有子物体
            List<GameObject> allObjects = new List<GameObject>();
            AddAllChildren(targetRoot, allObjects);
            
            int total = allObjects.Count;

            for (int i = 0; i < total; i++)
            {
                GameObject go = allObjects[i];
                if (EditorUtility.DisplayCancelableProgressBar("查找丢失脚本", $"正在检查 ({i + 1}/{total}): {go.name}", (float)i / total))
                {
                    break;
                }

                // 组合多种检测方式
                int missingCount = 0;
                
                // 方式1: 使用 GameObjectUtility (Unity 官方推荐)
                missingCount = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);

                // 方式2: 如果方式1没找出来，手动检查组件数组中的 null 值
                // 有时 Prefab 覆盖导致的丢失脚本通过方式1查不出来
                if (missingCount == 0)
                {
                    Component[] components = go.GetComponents<Component>();
                    foreach (var comp in components)
                    {
                        if (comp == null)
                        {
                            missingCount++;
                        }
                    }
                }

                // 方式3: 检查序列化属性 (最底层，能够发现 Prefab 实例中由于原始 Prefab 丢失脚本导致的残留)
                if (missingCount == 0)
                {
                    SerializedObject so = new SerializedObject(go);
                    SerializedProperty componentsProp = so.FindProperty("m_Component");
                    if (componentsProp != null && componentsProp.isArray)
                    {
                        for (int j = 0; j < componentsProp.arraySize; j++)
                        {
                            SerializedProperty prop = componentsProp.GetArrayElementAtIndex(j).FindPropertyRelative("component");
                            // 如果 component 引用为 null，但该位置确实应该有一个组件，则判定为丢失
                            if (prop != null && prop.objectReferenceValue == null)
                            {
                                missingCount++;
                            }
                        }
                    }
                }

                if (missingCount > 0)
                {
                    results.Add(new MissingScriptResult
                    {
                        gameObject = go,
                        missingCount = missingCount
                    });
                }
            }

            EditorUtility.ClearProgressBar();
            isSearching = false;
        }

        private void RemoveMissingScriptsFromObject(GameObject go)
        {
            int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            Debug.Log($"从 {go.name} 中移除了 {count} 个丢失脚本");
            EditorUtility.SetDirty(go);
        }

        private void RemoveAllMissingScripts()
        {
            int totalRemoved = 0;
            foreach (var result in results)
            {
                if (result.gameObject != null)
                {
                    totalRemoved += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(result.gameObject);
                    EditorUtility.SetDirty(result.gameObject);
                }
            }
            Debug.Log($"共移除了 {totalRemoved} 个丢失脚本");
            FindMissingScripts(); // 刷新列表
        }

        private GameObject[] GetAllChildren(GameObject root)
        {
            List<GameObject> list = new List<GameObject>();
            AddAllChildren(root, list);
            return list.ToArray();
        }

        private void AddAllChildren(GameObject go, List<GameObject> list)
        {
            list.Add(go);
            foreach (Transform child in go.transform)
            {
                AddAllChildren(child.gameObject, list);
            }
        }
    }
}
