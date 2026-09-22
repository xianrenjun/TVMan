using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace PaoPao.Editor
{
    public class SceneReferenceFinderWindow : EditorWindow
    {
        private Object targetObject;
        private List<ReferenceResult> results = new List<ReferenceResult>();
        private Vector2 scrollPos;
        private bool isSearching = false;

        private class ReferenceResult
        {
            public GameObject gameObject;
            public Component component;
            public string propertyPath;
        }

        [MenuItem("PaoPao/场景资源查找器")]
        public static void ShowWindow()
        {
            GetWindow<SceneReferenceFinderWindow>("场景资源查找器");
        }

        private void OnGUI()
        {
            GUILayout.Label("场景资源查找器", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();
            targetObject = EditorGUILayout.ObjectField("要查找的对象:", targetObject, typeof(Object), true);
            if (GUILayout.Button("查找引用", GUILayout.Width(100)))
            {
                FindSceneReferences();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            if (isSearching)
            {
                EditorGUILayout.HelpBox("正在搜索中，请稍候...", MessageType.Info);
            }

            if (results.Count > 0)
            {
                GUILayout.Label($"找到 {results.Count} 处引用:", EditorStyles.label);
                scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
                foreach (var result in results)
                {
                    EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                    
                    EditorGUILayout.BeginVertical();
                    EditorGUILayout.ObjectField("物体:", result.gameObject, typeof(GameObject), true);
                    if (result.component != null)
                    {
                        EditorGUILayout.LabelField($"组件: {result.component.GetType().Name}");
                        EditorGUILayout.LabelField($"属性: {result.propertyPath}");
                    }
                    EditorGUILayout.EndVertical();

                    if (GUILayout.Button("选中", GUILayout.Width(50), GUILayout.Height(40)))
                    {
                        Selection.activeGameObject = result.gameObject;
                        EditorGUIUtility.PingObject(result.gameObject);
                    }
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.Space(2);
                }
                EditorGUILayout.EndScrollView();
            }
            else if (targetObject != null && !isSearching)
            {
                EditorGUILayout.HelpBox("在当前场景中未找到任何引用。", MessageType.None);
            }
        }

        private void FindSceneReferences()
        {
            if (targetObject == null)
            {
                EditorUtility.DisplayDialog("提示", "请先选择要查找的对象！", "确定");
                return;
            }

            results.Clear();
            isSearching = true;

            // 收集目标对象的所有相关对象（如果是GameObject，包含其所有Component）
            HashSet<Object> targetObjects = new HashSet<Object>();
            targetObjects.Add(targetObject);
            
            // 如果是场景中的对象，也检查其对应的 Prefab 资源
            Object prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(targetObject);
            if (prefabAsset != null) targetObjects.Add(prefabAsset);

            if (targetObject is GameObject targetGo)
            {
                foreach (var comp in targetGo.GetComponents<Component>())
                {
                    if (comp != null)
                    {
                        targetObjects.Add(comp);
                        Object compPrefab = PrefabUtility.GetCorrespondingObjectFromSource(comp);
                        if (compPrefab != null) targetObjects.Add(compPrefab);
                    }
                }
            }
            else if (targetObject is Component targetComp)
            {
                targetObjects.Add(targetComp.gameObject);
                Object goPrefab = PrefabUtility.GetCorrespondingObjectFromSource(targetComp.gameObject);
                if (goPrefab != null) targetObjects.Add(goPrefab);
            }

            List<GameObject> allObjects = new List<GameObject>();
            for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
            {
                UnityEngine.SceneManagement.Scene scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
                if (scene.isLoaded)
                {
                    GameObject[] rootObjects = scene.GetRootGameObjects();
                    foreach (var root in rootObjects)
                    {
                        AddAllChildren(root, allObjects);
                    }
                }
            }
            
            int total = allObjects.Count;
            int count = 0;

            foreach (GameObject go in allObjects)
            {
                count++;
                
                if (EditorUtility.DisplayCancelableProgressBar("查找场景引用", $"正在检查 ({count}/{total}): {go.name}", (float)count / total))
                {
                    break;
                }

                // 检查 GameObject 本身是否有引用（例如通过脚本引用的场景对象）
                Component[] components = go.GetComponents<Component>();
                foreach (Component comp in components)
                {
                    if (comp == null) continue;

                    SerializedObject so = new SerializedObject(comp);
                    SerializedProperty sp = so.GetIterator();

                    while (sp.Next(true)) // 使用 Next(true) 遍历所有属性，包括隐藏的
                    {
                        if (sp.propertyType == SerializedPropertyType.ObjectReference)
                        {
                            if (sp.objectReferenceValue != null && targetObjects.Contains(sp.objectReferenceValue))
                            {
                                // 过滤掉 Unity 内部属性，这些通常不是用户手动赋值的逻辑引用
                                string path = sp.propertyPath;
                                if (path == "m_GameObject" || path == "m_Children" || path == "m_Father" || 
                                    path.StartsWith("m_Children.") || path == "m_RootOrder" || 
                                    path == "m_CorrespondingSourceObject" || path == "m_PrefabInstance" || 
                                    path == "m_PrefabAsset")
                                {
                                    continue;
                                }

                                // 过滤掉组件对自己所属物体的引用
                                if (sp.objectReferenceValue == go || (sp.objectReferenceValue is Component c && c.gameObject == go))
                                {
                                    // 只有当属性名不是明显的逻辑变量名时才过滤
                                    // 大多数逻辑引用的变量名不会是 m_GameObject
                                    if (path == "m_GameObject") continue;
                                }

                                results.Add(new ReferenceResult
                                {
                                    gameObject = go,
                                    component = comp,
                                    propertyPath = path
                                });
                            }
                        }
                    }
                }
            }

            EditorUtility.ClearProgressBar();
            isSearching = false;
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
