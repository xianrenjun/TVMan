using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class LoggerUtility : MonoBehaviour
{

	private static int s_InstanceID = -1;
	private static object s_ConsoleWindow;
	private static object s_LogListView;
	private static FieldInfo s_ActiveTextFieldInfo;

	private static void GetConsoleWindowListView()
	{
		if (s_LogListView == null)
		{
			Assembly unityEditorAssembly = Assembly.GetAssembly(typeof(EditorWindow));
			System.Type consoleWindowType = unityEditorAssembly.GetType("UnityEditor.ConsoleWindow");
			FieldInfo fieldInfo = consoleWindowType.GetField("ms_ConsoleWindow", BindingFlags.Static | BindingFlags.NonPublic);
			s_ConsoleWindow = fieldInfo.GetValue(null);

			FieldInfo listViewFieldInfo = consoleWindowType.GetField("m_ListView", BindingFlags.Instance | BindingFlags.NonPublic);
			s_ActiveTextFieldInfo = consoleWindowType.GetField("m_ActiveText", BindingFlags.Instance | BindingFlags.NonPublic);
			s_LogListView = listViewFieldInfo.GetValue(s_ConsoleWindow);
		}

	}

	[UnityEditor.Callbacks.OnOpenAssetAttribute(0)]
	public static bool OnOpenAsset(int instanceID, int line)
	{
		if (s_InstanceID == -1)
		{
			s_InstanceID = AssetDatabase.LoadMainAssetAtPath("Assets/PaoPao/Model/Base/Log.cs").GetInstanceID();
		}
		//调试instanceID
		if (instanceID == s_InstanceID)
		{
			GetConsoleWindowListView();
			if (s_LogListView != null)
			{
				string statckTrack = (string)s_ActiveTextFieldInfo.GetValue(s_ConsoleWindow);
				if (!string.IsNullOrEmpty(statckTrack))
				{
					var fileNames = statckTrack.Split('\n');
					foreach (var item in fileNames)
					{
						if (string.IsNullOrEmpty(item) == false)
						{
							string getfile = @"Assets(.+).cs";
							string filePath = System.Text.RegularExpressions.Regex.Match(item, getfile).ToString();
							if (string.IsNullOrEmpty(filePath) == false)
							{
								if (Path.GetFileName(filePath) != "Log.cs")
								{
									string getline = @"Assets(.+):\d+";
									string fileLine = System.Text.RegularExpressions.Regex.Match(item, getline).ToString();
									fileLine = fileLine.Replace(filePath + ":", "");
									AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<MonoScript>(filePath), int.Parse(fileLine));
									return true;
								}
							}
						}

					}
				}
			}
		}
		return false;
	}
}
