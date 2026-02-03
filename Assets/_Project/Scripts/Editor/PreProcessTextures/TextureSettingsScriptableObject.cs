using AmplifyShaderEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TS
{
    [CreateAssetMenu(fileName = "Texture Import Settings", menuName = "ScriptableObjects/TextureSettings", order = 1)]
    public class TextureSettingsScriptableObject : ScriptableObject
    {
        public TextureSettings[] textureSettings;

    }

    [Serializable]
    public class TextureSettings
    {
        public string containsTheString;
        public TextureImporterType textureImporterType;
        public bool isSRGB;
        public bool hasMipMaps;
        public int maxTextureSize;
        public TextureWrapMode wrapMode;
    }

   
}
