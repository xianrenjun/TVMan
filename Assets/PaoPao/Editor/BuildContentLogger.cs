using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Text;
using System.Linq;

namespace PaoPao.Editor
{
    public class BuildContentLogger : IPostprocessBuildWithReport
    {
        public int callbackOrder { get { return 0; } }

        public void OnPostprocessBuild(BuildReport report)
        {
            // 生成报告的路径：项目根目录/BuildReport_Timestamp.csv
            string fileName = $"BuildReport_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv";
            string reportPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, fileName);
            
            StringBuilder sb = new StringBuilder();
            
            // 1. 总体概况
            sb.AppendLine("Build Summary");
            sb.AppendLine($"Platform,{report.summary.platform}");
            sb.AppendLine($"Result,{report.summary.result}");
            sb.AppendLine($"Total Time,{report.summary.totalTime}");
            sb.AppendLine($"Total Size,{EditorUtility.FormatBytes((long)report.summary.totalSize)}");
            sb.AppendLine();

            // 2. 输出文件列表 (构建生成的 .exe, .dll, .assets 等)
            sb.AppendLine("--- Output Files (构建产物) ---");
            sb.AppendLine("FilePath,Size(Bytes),Size(Readable),Role");
            
            foreach (var file in report.GetFiles())
            {
                sb.AppendLine($"\"{file.path}\",{file.size},\"{EditorUtility.FormatBytes((long)file.size)}\",\"{file.role}\"");
            }
            sb.AppendLine();
            
            // 3. 打包资源列表 (Packed Assets) - 包含具体的图片、脚本、预制体等
            // 注意：这需要 Unity 在构建时收集了相关信息
            if (report.packedAssets != null && report.packedAssets.Length > 0)
            {
                sb.AppendLine("--- Packed Source Assets (引用资源详情) ---");
                sb.AppendLine("SourceAssetPath,PackedSize(Bytes),PackedSize(Readable)");
                
                foreach (var packedAsset in report.packedAssets)
                {
                    foreach (var content in packedAsset.contents)
                    {
                        sb.AppendLine($"\"{content.sourceAssetPath}\",{content.packedSize},\"{EditorUtility.FormatBytes((long)content.packedSize)}\"");
                    }
                }
            }
            else
            {
                sb.AppendLine("--- Packed Source Assets ---");
                sb.AppendLine("No detailed asset information available in this report. (Check Editor Log for more details if needed)");
            }

            try 
            {
                File.WriteAllText(reportPath, sb.ToString(), Encoding.UTF8);
                Debug.Log($"<color=green><b>[BuildContentLogger]</b></color> 构建文件报告已生成: <b>{reportPath}</b>");
                
                // 自动打开报告文件（可选，防止打扰用户可注释掉）
                // Application.OpenURL(reportPath);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"无法保存构建报告: {e.Message}");
            }
        }
    }
}
