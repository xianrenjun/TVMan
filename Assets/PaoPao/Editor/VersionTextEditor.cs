using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;



namespace PaoPao
{

    public class VersionTextEditor : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmm");
            PlayerSettings.bundleVersion = timestamp;

            Debug.Log($"[Build] 设置版本号为时间戳: {timestamp}");
        }
    }

}

