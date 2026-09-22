using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;

namespace PaoPao
{
    /// <summary>
    /// Git工具
    /// </summary>
    public static class SetBundleEditor
    {

        /// <summary>
        /// 拉取选择文件所在目录文件
        /// </summary>
        [MenuItem("Assets/设置为Bundle", false, 300)]
        public static void Run()
        {

            List<string> pathList = new List<string>();
            Object[] objects = Selection.objects;
            for (int i = 0; i < objects.Length; i++)
            {

                var obj = objects[i];
                if (obj.GetType() == typeof(UnityEngine.GameObject) || obj.GetType() == typeof(UnityEditor.SceneAsset) || obj.GetType() == typeof(SpriteAtlas))
                {
                    // 获取资源的路径
                    string assetPath = AssetDatabase.GetAssetPath(obj);

                    // 获取资源的导入器
                    AssetImporter assetImporter = AssetImporter.GetAtPath(assetPath);

                    // 设置AssetBundle的名称
                    assetImporter.assetBundleName = obj.name;

                    // 应用修改
                    assetImporter.SaveAndReimport();
                }
                else if (obj.GetType() == typeof(Font))// || obj.GetType() == typeof(TMP_FontAsset)
                {
                    // 获取资源的路径
                    string assetPath = AssetDatabase.GetAssetPath(obj);

                    // 获取资源的导入器
                    AssetImporter assetImporter = AssetImporter.GetAtPath(assetPath);

                    // 设置AssetBundle的名称
                    assetImporter.assetBundleName = "font";

                    // 应用修改
                    assetImporter.SaveAndReimport();
                }
                else if (obj.GetType() == typeof(TextAsset))
                {
                    // 获取资源的路径
                    string assetPath = AssetDatabase.GetAssetPath(obj);

                    // 获取资源的导入器
                    AssetImporter assetImporter = AssetImporter.GetAtPath(assetPath);

                    // 设置AssetBundle的名称
                    assetImporter.assetBundleName = obj.name;

                    // 应用修改
                    assetImporter.SaveAndReimport();
                }
                else
                {
                    // 获取资源的路径
                    string assetPath = AssetDatabase.GetAssetPath(obj);

                    // 获取资源的导入器
                    AssetImporter assetImporter = AssetImporter.GetAtPath(assetPath);

                    // 设置AssetBundle的名称
                    assetImporter.assetBundleName = obj.name;

                    // 应用修改
                    assetImporter.SaveAndReimport();
                    //Log.Error("设置bundle失败", obj.GetType());
                }
            }
            if (objects.Length == 0)
            {
                Log.Debug("设置bundle失败,没有选择对象");
            }
        }

    }
}