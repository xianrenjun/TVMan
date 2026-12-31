using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace PaoPao
{
    public static class MigrateGameScreenshots
    {
        private const string SourceAssetPath = "Assets/Screenshots";
        private const string MenuPath = "PaoPao/一键迁移游戏截图";

        [MenuItem(MenuPath)]
        public static void Run()
        {
            try
            {
                var assets = new DirectoryInfo(Application.dataPath);
                string source = Path.Combine(assets.FullName, "Screenshots");
                string destination = Path.Combine(assets.Parent.FullName, "screenshot");

                if (!Directory.Exists(source))
                {
                    EditorUtility.DisplayDialog("一键迁移游戏截图", "没有找到 Assets/Screenshots。", "确定");
                    return;
                }

                RejectLink(source);
                RejectLink(destination);
                string[] entries = Directory.GetFileSystemEntries(source);
                if (entries.Any(path => Directory.Exists(path) ||
                    (!HasExtension(path, ".png") && !HasExtension(path, ".meta"))))
                {
                    throw new IOException("截图目录含有子目录或其他文件，无法安全清理。");
                }

                string[] screenshots = entries.Where(path => HasExtension(path, ".png"))
                    .OrderBy(ReadTimestamp)
                    .ThenBy(Path.GetFileName, StringComparer.Ordinal)
                    .ToArray();
                if (screenshots.Length == 0)
                {
                    EditorUtility.DisplayDialog("一键迁移游戏截图", "截图目录里没有 PNG。", "确定");
                    return;
                }

                Directory.CreateDirectory(destination);
                for (int index = 0; index < screenshots.Length; index++)
                {
                    string outputName = FormattableString.Invariant($"{index / 3}-{index % 3}.png");
                    string outputPath = Path.Combine(destination, outputName);
                    RejectLink(outputPath);
                    File.Copy(screenshots[index], outputPath, overwrite: true);
                }

                if (!AssetDatabase.DeleteAsset(SourceAssetPath))
                    throw new IOException("PNG 已复制，但 Unity 未能删除源目录。");

                Debug.Log($"已迁移 {screenshots.Length} 张游戏截图到 {destination}");
            }
            catch (Exception exception)
            {
                Debug.LogError($"迁移游戏截图失败，可修正问题后重试。\n{exception}");
                EditorUtility.DisplayDialog("迁移游戏截图失败", exception.Message, "确定");
            }
        }

        private static bool HasExtension(string path, string extension)
        {
            return string.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase);
        }

        private static DateTime ReadTimestamp(string path)
        {
            var suffix = Regex.Match(Path.GetFileNameWithoutExtension(path), @"[0-9]{8}_[0-9]{6}$");
            if (suffix.Success && DateTime.TryParseExact(suffix.Value, "yyyyMMdd_HHmmss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime timestamp))
            {
                return timestamp;
            }

            throw new FormatException($"无法识别截图时间戳：{Path.GetFileName(path)}");
        }

        private static void RejectLink(string path)
        {
            if ((Directory.Exists(path) || File.Exists(path)) &&
                (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            {
                throw new IOException($"截图迁移路径不能是链接：{path}");
            }
        }
    }
}
