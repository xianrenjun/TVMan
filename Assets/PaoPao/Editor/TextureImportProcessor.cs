using UnityEngine;
using UnityEditor;

public class TextureImportProcessor : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        // 获取纹理导入器
        TextureImporter textureImporter = (TextureImporter)assetImporter;
        
        // 检查是否是新导入的纹理文件
        if (textureImporter.textureType == TextureImporterType.Default)
        {
            // 设置纹理类型为Sprite (2D and UI)
            textureImporter.textureType = TextureImporterType.Sprite;
            
            // 可选：设置其他Sprite相关属性
            textureImporter.spriteImportMode = SpriteImportMode.Single;
            textureImporter.alphaIsTransparency = true;
            textureImporter.mipmapEnabled = false;
            
            // 输出日志信息
            Debug.Log($"自动设置纹理类型为Sprite: {assetPath}");
        }
    }
}