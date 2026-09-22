using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;


namespace PaoPao
{

    public class FileVersionInfo
    {
        public string File;
        public string MD5;
        public long Size;
    }

    public class VersionInfo
    {
        public string Version;

        public long TotalSize;

        public string Hash;

        public Dictionary<string, FileVersionInfo> FileInfoDict = new Dictionary<string, FileVersionInfo>();

        public void EndInit(string version)
        {
            Version = version;
            Hash = RunCommandSync("git log -n1 --format=format:\"%H\"");
            foreach (FileVersionInfo fileVersionInfo in this.FileInfoDict.Values)
            {
                this.TotalSize += fileVersionInfo.Size;
            }
        }
        static string RunCommandSync(string command)
        {
            var processInfo = new ProcessStartInfo("cmd.exe", "/c " + command)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                WorkingDirectory = Path.GetDirectoryName(Application.dataPath) // 设置工作目录为当前程序的目录
            };

            var process = Process.Start(processInfo);
            process.WaitForExit();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            if (!string.IsNullOrEmpty(error))
            {
                Log.Error(error);
            }
            return output;
        }
    }
}


