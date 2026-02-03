using UnityEngine;
using UnityEditor;

namespace TS
{
    public class TextureImportManager : AssetPostprocessor
    {
        TextureSettingsScriptableObject _textureSettingsScriptableObject;

        private void OnPreprocessTexture()
        {
            if(_textureSettingsScriptableObject == null)
            {
                _textureSettingsScriptableObject = (TextureSettingsScriptableObject)AssetDatabase.LoadAssetAtPath("Assets/_Project/Scripts/Editor/PreProcessTextures/Texture Import Settings.asset", typeof(TextureSettingsScriptableObject));
            }

            foreach (TextureSettings ts in _textureSettingsScriptableObject.textureSettings)
            {
                if (assetPath.Contains(ts.containsTheString, System.StringComparison.OrdinalIgnoreCase))
                {
                    TextureImporter textureImporter = (TextureImporter)assetImporter;
                    textureImporter.textureType = ts.textureImporterType;
                    textureImporter.sRGBTexture = ts.isSRGB;
                    textureImporter.wrapMode = ts.wrapMode;
                    textureImporter.maxTextureSize = ts.maxTextureSize;
                    textureImporter.mipmapEnabled = ts.hasMipMaps;
                }
            }
        }
    }
}
