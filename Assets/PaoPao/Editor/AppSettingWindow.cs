using UnityEngine;
using UnityEditor;
using PaoPao;

public class AppSettingWindow : EditorWindow
{
    private AppSetting _appSetting;
    private Editor _editor;
    private Vector2 _scrollPosition;

    [MenuItem("PaoPao/AppSetting Window")]
    public static void ShowWindow()
    {
        GetWindow<AppSettingWindow>("AppSetting");
    }

    private void OnEnable()
    {
        AppSettingEditor.CreateAllAppIdFolders();
        LoadAppSetting();
    }

    private void LoadAppSetting()
    {
        _appSetting = Resources.Load<AppSetting>("AppSetting");
        
        if (_appSetting == null)
        {
             string[] guids = AssetDatabase.FindAssets("t:AppSetting");
             if (guids.Length > 0)
             {
                 string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                 _appSetting = AssetDatabase.LoadAssetAtPath<AppSetting>(path);
             }
        }
        
        if (_appSetting != null)
        {
            // Update the editor if the target has changed
            if (_editor != null && _editor.target != _appSetting)
            {
                DestroyImmediate(_editor);
                _editor = null;
            }
            
            if (_editor == null)
            {
                _editor = Editor.CreateEditor(_appSetting);
            }
        }
    }

    private void OnGUI()
    {
        if (_appSetting == null)
        {
             LoadAppSetting();
             if (_appSetting == null)
             {
                 EditorGUILayout.HelpBox("AppSetting asset not found!", MessageType.Error);
                 if (GUILayout.Button("Refresh"))
                 {
                     LoadAppSetting();
                 }
                 return;
             }
        }

        // Ensure editor is valid
        if (_editor == null)
        {
            _editor = Editor.CreateEditor(_appSetting);
        }

        _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
        
        // Draw the custom inspector
        _editor.OnInspectorGUI();

        EditorGUILayout.EndScrollView();
    }

    private void OnDisable()
    {
        if (_editor != null)
        {
            DestroyImmediate(_editor);
            _editor = null;
        }
    }
}
