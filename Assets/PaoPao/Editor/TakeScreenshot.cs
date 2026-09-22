using UnityEngine;
using UnityEditor;
using System.IO;


namespace PaoPao
{
    public class TakeScreenshot
    {
        [MenuItem("PaoPao/Take Screenshot %#k")] // Ctrl+Shift+K 快捷键
        public static void Run()
        {
            // 创建保存路径
            string folderPath = Path.Combine(Application.dataPath, "Screenshots");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // 文件名：时间戳
            string fileName = "Screenshot_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
            string fullPath = Path.Combine(folderPath, fileName);

            // 获取 GameView 分辨率
            int width = (int)Handles.GetMainGameViewSize().x;
            int height = (int)Handles.GetMainGameViewSize().y;

            // 渲染并保存
            Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
            ScreenCapture.CaptureScreenshot(fullPath);
            Debug.Log($"Screenshot saved: {fullPath}");

            // 刷新 Unity 资源视图
            AssetDatabase.Refresh();
        }
    }

    // 辅助类：获取 GameView 尺寸
    public static class Handles
    {
        public static Vector2 GetMainGameViewSize()
        {
            System.Type T = System.Type.GetType("UnityEditor.GameView,UnityEditor");
            System.Reflection.MethodInfo GetSizeOfMainGameView = T.GetMethod("GetSizeOfMainGameView",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            object res = GetSizeOfMainGameView.Invoke(null, null);
            return (Vector2)res;
        }
    }

}
