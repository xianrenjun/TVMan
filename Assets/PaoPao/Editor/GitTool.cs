using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// git tool
/// </summary>
public static class GitTool 
{
    /// <summary>
    /// TortoiseGitProc.exe路径
    /// </summary>
    private static string TortoiseGitProcPath = @"C:\Program Files\TortoiseGit\bin\TortoiseGitProc.exe";

    private const string CMD_PATH_FMT = "/command:{0} /path:{1} ";//closeonend:0";//命令头
    private const string CMD_UPDATE = "pull";       //拉取
    private const string CMD_COMMIT = "commit";     //提交
    private const string CMD_Push = "push";     //推
    private const string CMD_Log = "log";           //显示日志

    /// <summary>
    /// Assets根路径
    /// </summary>
    /// <returns></returns>
    private static string GetRootPath()
    {
        return Application.dataPath;
    }
    /// <summary>
    /// 文件路径
    /// </summary>
    /// <returns></returns>
    private static List<string> GetCurrentPath()
    {
        List<string> pathList = new List<string>();
        Object[] objects = Selection.objects;
        for (int i = 0; i < objects.Length; i++)
        {
            pathList.Add(AssetDatabase.GetAssetPath(objects[i]));
        }
        return pathList;
    }
    /// <summary>
    /// 拉取选择文件所在目录文件
    /// </summary>
    [MenuItem("Assets/版本控制/Git 拉取", false, 202)]
    public static void Update()
    {
        CMDGit(CMD_UPDATE, GetRootPath());
    }

    /// <summary>
    /// 提交选择文件所在目录文件
    /// </summary>
    [MenuItem("Assets/版本控制/Git 提交", false, 203)]
    public static void Commit()
    {
        CMDGit(CMD_COMMIT, GetRootPath());
    }

    /// <summary>
    /// 提交选择文件所在目录文件
    /// </summary>
    [MenuItem("Assets/版本控制/Git 日志", false, 204)]
    public static void ShowLog()
    {
        CMDGit(CMD_Log, GetRootPath());
    }

    private static void CMDGit(string cmd, string path)
    {
        CMD(cmd, path, false);
    }
    private static void CMDGit(string cmd, List<string> pathList)
    {
        if (pathList.Count < 1)
        {
            EditorUtility.DisplayDialog("操作失败", "未选中文件", "确定");
            return;
        }

        string path = pathList[0];
        for (int i = 1; i < pathList.Count; i++)
        {
            path += $"*{pathList[i]}";
        }

        CMD(cmd, path, false);
    }
    private static void CMD(string cmd, string path, bool waitFortExit, string url = "")
    {

        try
        {
            if (!File.Exists(TortoiseGitProcPath))//如果默认TortoiseGit目录没有，使用环境变量找一下
            {
                TortoiseGitProcPath = System.Array.Find(System.Environment.GetEnvironmentVariable("path").Split(';'), p => p.Contains("TortoiseGit")) + "/TortoiseGitProc.exe";
            }
            if (waitFortExit)
            {
                Process.Start(TortoiseGitProcPath, string.Format(CMD_PATH_FMT, cmd, path)).WaitForExit();
            }
            else
            {
                Process.Start(TortoiseGitProcPath, string.Format(CMD_PATH_FMT, cmd, path));
            }
        }
        catch (System.Exception e)
        {
            EditorUtility.DisplayDialog("操作失败", "找不到TortoiseGitProc.exe,请检查路径:" + TortoiseGitProcPath + "\r\n\r\n" + e, "确定");
        }
    }
}
