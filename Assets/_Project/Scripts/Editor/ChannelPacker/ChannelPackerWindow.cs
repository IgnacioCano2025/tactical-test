using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

public class ChannelPackerWindow : EditorWindow
{
    private string textureName;

    private Texture2D r;
    private Texture2D g;
    private Texture2D b;
    private Texture2D a;

    private readonly int groupR = 10;
    private readonly int groupG = 90;
    private readonly int groupB = 170;
    private readonly int groupA = 250;

    private const string blackTexturePath = "Assets/_Project/Scripts/Editor/ChannelPacker/Black";

    private TextureImporter rImporter;
    private TextureImporter gImporter;
    private TextureImporter bImporter;
    private TextureImporter aImporter;

    private string rPath;
    private string gPath;
    private string bPath;
    private string aPath;

    private string finalPath;

    public IMGFORMAT imf;
    public TEXFORMAT tf;
    private CHANNEL swizzleR;
    private CHANNEL swizzleG;
    private CHANNEL swizzleB;
    private CHANNEL swizzleA;

    private CHANNEL channelPath;

    private Color[] rr;
    private Color[] gg;
    private Color[] bb;
    private Color[] aa;

    private List<float> rList = new();
    private List<float> gList = new();
    private List<float> bList = new();
    private List<float> aList = new();

    private string path;
    private Texture2D output;

    [MenuItem("Tools/Channel Packer #&c")]
    public static void ShowWindow()
    {
        ChannelPackerWindow channelPackerWindow = GetWindow<ChannelPackerWindow>("Channel Packer");
        channelPackerWindow.minSize = channelPackerWindow.maxSize = new Vector2(255f, 460f);
        channelPackerWindow.tf = TEXFORMAT.ARGB32;
    }

    private void OnGUI()
    {
        r = (Texture2D)EditorGUI.ObjectField(new Rect(10f, groupR, 200f, 200f), "R Channel", r, typeof(Texture2D), false);
        g = (Texture2D)EditorGUI.ObjectField(new Rect(10f, groupG, 200f, 200f), "G Channel", g, typeof(Texture2D), false);
        b = (Texture2D)EditorGUI.ObjectField(new Rect(10f, groupB, 200f, 200f), "B Channel", b, typeof(Texture2D), false);
        a = (Texture2D)EditorGUI.ObjectField(new Rect(10f, groupA, 200f, 200f), "A Channel", a, typeof(Texture2D), false);

        if (r) rPath = AssetDatabase.GetAssetPath(r);
        if (g) gPath = AssetDatabase.GetAssetPath(g);
        if (b) bPath = AssetDatabase.GetAssetPath(b);
        if (a) aPath = AssetDatabase.GetAssetPath(a);

        if (rPath != null)
        {
            rImporter = (TextureImporter)AssetImporter.GetAtPath(rPath);
        }

        if (gPath != null)
        {
            gImporter = (TextureImporter)AssetImporter.GetAtPath(gPath);
        }
        if (bPath != null)
        {
            bImporter = (TextureImporter)AssetImporter.GetAtPath(bPath);
        }
        if (aPath != null)
        {
            aImporter = (TextureImporter)AssetImporter.GetAtPath(aPath);
        }

        Event e = Event.current;

        if (e.commandName == "R64")
        {
            rImporter.maxTextureSize = 64;
            AssetDatabase.ImportAsset(rPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "R128")
        {
            rImporter.maxTextureSize = 128;
            AssetDatabase.ImportAsset(rPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "R256")
        {
            rImporter.maxTextureSize = 256;
            AssetDatabase.ImportAsset(rPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "R512")
        {
            rImporter.maxTextureSize = 512;
            AssetDatabase.ImportAsset(rPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "R1024")
        {
            rImporter.maxTextureSize = 1024;
            AssetDatabase.ImportAsset(rPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "R2048")
        {
            rImporter.maxTextureSize = 2048;
            AssetDatabase.ImportAsset(rPath, ImportAssetOptions.ForceUpdate);
        }

        if (e.commandName == "G64")
        {
            rImporter.maxTextureSize = 64;
            AssetDatabase.ImportAsset(gPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "G128")
        {
            rImporter.maxTextureSize = 128;
            AssetDatabase.ImportAsset(gPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "G256")
        {
            rImporter.maxTextureSize = 256;
            AssetDatabase.ImportAsset(gPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "G512")
        {
            rImporter.maxTextureSize = 512;
            AssetDatabase.ImportAsset(gPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "G1024")
        {
            rImporter.maxTextureSize = 1024;
            AssetDatabase.ImportAsset(gPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "G2048")
        {
            rImporter.maxTextureSize = 2048;
            AssetDatabase.ImportAsset(gPath, ImportAssetOptions.ForceUpdate);
        }

        if (e.commandName == "B64")
        {
            rImporter.maxTextureSize = 64;
            AssetDatabase.ImportAsset(bPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "B128")
        {
            rImporter.maxTextureSize = 128;
            AssetDatabase.ImportAsset(bPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "B256")
        {
            rImporter.maxTextureSize = 256;
            AssetDatabase.ImportAsset(bPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "B512")
        {
            rImporter.maxTextureSize = 512;
            AssetDatabase.ImportAsset(bPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "B1024")
        {
            rImporter.maxTextureSize = 1024;
            AssetDatabase.ImportAsset(bPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "B2048")
        {
            rImporter.maxTextureSize = 2048;
            AssetDatabase.ImportAsset(bPath, ImportAssetOptions.ForceUpdate);
        }

        if (e.commandName == "A64")
        {
            rImporter.maxTextureSize = 64;
            AssetDatabase.ImportAsset(aPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "A128")
        {
            rImporter.maxTextureSize = 128;
            AssetDatabase.ImportAsset(aPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "A256")
        {
            rImporter.maxTextureSize = 256;
            AssetDatabase.ImportAsset(aPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "A512")
        {
            rImporter.maxTextureSize = 512;
            AssetDatabase.ImportAsset(aPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "A1024")
        {
            rImporter.maxTextureSize = 1024;
            AssetDatabase.ImportAsset(aPath, ImportAssetOptions.ForceUpdate);
        }
        if (e.commandName == "A2048")
        {
            rImporter.maxTextureSize = 2048;
            AssetDatabase.ImportAsset(aPath, ImportAssetOptions.ForceUpdate);
        }


        if (rImporter != null && !rImporter.isReadable)
        {
            EditorGUI.HelpBox(new Rect(0f, groupR + 50f, 140f, 30f), "Texture is not readable!", MessageType.Error);
            GUILayout.BeginArea(new Rect(150f, groupR + 50f, 50f, 50f));
            if (GUILayout.Button("Fix", GUILayout.Width(30f), GUILayout.Height(30f))) 
            {
                rImporter.isReadable = true;
                AssetDatabase.ImportAsset(rPath, ImportAssetOptions.ForceUpdate);
            }
            GUILayout.EndArea();
        }
        if (rImporter != null)
        {
            GUILayout.BeginArea(new Rect(70f, groupR + 32.5f, 120, 15f));
            if (GUILayout.Button("Change Size", GUILayout.Width(85f), GUILayout.Height(20f)))
            {
                SizeSelector window = (SizeSelector)GetWindow(typeof(SizeSelector), true, "Change Size");
                window.selectedChannel = "R";
                window.minSize = window.maxSize = new Vector2(100f, 130f);
            }
            GUILayout.EndArea();
        }

        
        if (gImporter != null && !gImporter.isReadable)
        {
            EditorGUI.HelpBox(new Rect(0f, groupG + 50f, 140f, 30f), "Texture is not readable!", MessageType.Error);
            GUILayout.BeginArea(new Rect(150f, groupG + 50, 50f, 50f));
            if (GUILayout.Button("Fix", GUILayout.Width(30f), GUILayout.Height(30f)))
            {
                gImporter.isReadable = true;
                AssetDatabase.ImportAsset(gPath, ImportAssetOptions.ForceUpdate);
            }
            GUILayout.EndArea();
        }
        if (gImporter != null)
        {
            GUILayout.BeginArea(new Rect(70f, groupG + 32.5f, 120f, 15f));
            if (GUILayout.Button("Change Size", GUILayout.Width(85f), GUILayout.Height(20f)))
            {
                SizeSelector window = (SizeSelector)GetWindow(typeof(SizeSelector), true, "Change Size");
                window.selectedChannel = "G";
                window.minSize = window.maxSize = new Vector2(100, 130);
            }
            GUILayout.EndArea();
        }

        if (bImporter != null && !bImporter.isReadable)
        {
            EditorGUI.HelpBox(new Rect(0f, groupB + 50f, 140f, 30f), "Texture is not readable!", MessageType.Error);
            GUILayout.BeginArea(new Rect(150f, groupB + 50f, 50f, 50f));
            if (GUILayout.Button("Fix", GUILayout.Width(30f), GUILayout.Height(30f)))
            {
                bImporter.isReadable = true;
                AssetDatabase.ImportAsset(bPath, ImportAssetOptions.ForceUpdate);
            }
            GUILayout.EndArea();
        }
        if (bImporter != null)
        {
            GUILayout.BeginArea(new Rect(70f, groupB + 32.5f, 120f, 15f));
            if (GUILayout.Button("Change Size", GUILayout.Width(85f), GUILayout.Height(20f)))
            {
                SizeSelector window = (SizeSelector)GetWindow(typeof(SizeSelector), true, "Change Size");
                window.selectedChannel = "B";
                window.minSize = window.maxSize = new Vector2(100f, 130f);
            }
            GUILayout.EndArea();
        }

        if (aImporter != null && !aImporter.isReadable)
        {
            EditorGUI.HelpBox(new Rect(0f, groupA + 50f, 140f, 30f), "Texture is not readable!", MessageType.Error);
            GUILayout.BeginArea(new Rect(150f, groupA + 50f, 50f, 50f));
            if (GUILayout.Button("Fix", GUILayout.Width(30f), GUILayout.Height(30f)))
            {
                aImporter.isReadable = true;
                AssetDatabase.ImportAsset(aPath, ImportAssetOptions.ForceUpdate);
            }
            GUILayout.EndArea();
        }
        if (aImporter != null)
        {
            GUILayout.BeginArea(new Rect(70, groupA + 32.5f, 120, 15));
            if (GUILayout.Button("Change Size", GUILayout.Width(85), GUILayout.Height(20)))
            {
                SizeSelector window = (SizeSelector)GetWindow(typeof(SizeSelector), true, "Change Size");
                window.selectedChannel = "A";
                window.minSize = window.maxSize = new Vector2(100f, 130f);
            }
            GUILayout.EndArea();
        }


        if (r != null) EditorGUI.LabelField(new Rect(0f, groupR + 20f, 140f, 30f), r.name + "\n" + r.width.ToString() + " x " + r.height.ToString());
        if (g != null) EditorGUI.LabelField(new Rect(0f, groupG + 20f, 140f, 30f), g.name + "\n" + g.width.ToString() + " x " + g.height.ToString());
        if (b != null) EditorGUI.LabelField(new Rect(0f, groupB + 20f, 140f, 30f), b.name + "\n" + b.width.ToString() + " x " + b.height.ToString());
        if (a != null) EditorGUI.LabelField(new Rect(0f, groupA + 20f, 140f, 30f), a.name + "\n" + a.width.ToString() + " x " + a.height.ToString());


        //EditorGUI.LabelField(new Rect(1, 250, 100, 100), "Output");
        if (output) EditorGUI.DrawPreviewTexture(new Rect(65f, 300f, 70f, 70f), output);

        EditorGUI.LabelField(new Rect(1f, 380f, 200f, 100f), "Use Path from Channel");
        channelPath = (CHANNEL)EditorGUI.EnumPopup(new Rect(210f, 420f, 40f, 10f), "", channelPath);
        textureName = EditorGUI.TextField(new Rect(5f, 380f, 180f, 18f), textureName);

        tf = (TEXFORMAT)EditorGUI.EnumPopup(new Rect(1f, 400f, 250f, 250f), "Texture Format", tf);
        swizzleR = (CHANNEL)EditorGUI.EnumPopup(new Rect(210f, groupR, 40f, 10f), "", swizzleR);
        swizzleG = (CHANNEL)EditorGUI.EnumPopup(new Rect(210f, groupG, 40f, 10f), "", swizzleG);
        swizzleB = (CHANNEL)EditorGUI.EnumPopup(new Rect(210f, groupB, 40f, 10f), "", swizzleB);
        swizzleA = (CHANNEL)EditorGUI.EnumPopup(new Rect(210f, groupA, 40f, 10f), "", swizzleA);
        imf = (IMGFORMAT)EditorGUI.EnumPopup(new Rect(200f, 380f, 50f, 10f), "", imf);

        GUILayout.BeginArea(new Rect(0f, 440f, 100f, 20f));
        EditorGUI.BeginDisabledGroup(!r || !g || !b || !a || string.IsNullOrEmpty(textureName));
        if (GUILayout.Button("Pack Channels"))
        {
            output = new Texture2D(r.width, r.height);
            //output.SetPixel(0, 0, Color.black);
            PackTexture();
            Repaint();
        }
        EditorGUI.EndDisabledGroup();
        GUILayout.EndArea();

        GUILayout.BeginArea(new Rect(120f, 440f, 50f, 20f));
        EditorGUI.BeginDisabledGroup(!r && !g && !b && !a);
        if (GUILayout.Button("Clear"))
        {
            r = null;
            g = null;
            b = null;
            a = null;

            rr = new Color[0];
            gg = new Color[0];
            bb = new Color[0];
            aa = new Color[0];

            rPath = string.Empty;
            gPath = string.Empty;
            bPath = string.Empty;
            aPath = string.Empty;

            rList = new List<float>();
            gList = new List<float>();
            bList = new List<float>();
            aList = new List<float>();

            rImporter = null;
            gImporter = null;
            bImporter = null;
            aImporter = null;

            output = null;
        }
        EditorGUI.EndDisabledGroup();
        GUILayout.EndArea();
    }

    private void PackTexture()
    {
        EditorUtility.DisplayProgressBar("Packing Texture", "Getting Pixels", 0.0f);

        if (r == null)
        {
            byte[] rawData = File.ReadAllBytes(GuessPath());
            r.LoadImage(rawData);
        }
        if (g == null)
        {
            byte[] rawData = File.ReadAllBytes(GuessPath());
            g.LoadImage(rawData);
        }
        if (b == null)
        {
            byte[] rawData = File.ReadAllBytes(GuessPath());
            b.LoadImage(rawData);
        }
        if (a == null)
        {
            byte[] rawData = File.ReadAllBytes(GuessPath());
            Debug.Log(GuessPath());
            Texture2D tempTex = new(1, 1);
            tempTex.LoadImage(rawData);
            a = tempTex;
        }
        rr = r.GetPixels();
        gg = g.GetPixels();
        bb = b.GetPixels();
        aa = a.GetPixels();

        EditorUtility.DisplayProgressBar("Packing Texture", "Swizzle", 0.1f);
        Swizzle();


        List<Color> finalColors = new();

        for (int i = 0; i < rList.Count; i++)
        {
            EditorUtility.DisplayProgressBar("Packing Texture", "Getting Pixels", i / rList.Count);
            Color c = new(rList[i], gList[i], bList[i], aList[i]);
            finalColors.Add(c);
        }

        output = new Texture2D(r.width, r.height, GetTextureFormat(), false, false);
        EditorUtility.DisplayProgressBar("Packing Texture", "Setting Pixels", 0.5f);
        Color[] finalArray = finalColors.ToArray();
#pragma warning disable UNT0017 // SetPixels invocation is slow
        output.SetPixels(finalArray);
#pragma warning restore UNT0017 // SetPixels invocation is slow

        output.Apply();

        EditorUtility.DisplayProgressBar("Packing Texture", "Applying to Texture", 0.7f);

        

        switch(channelPath)
        {
            case (CHANNEL.R):
                {
                    string tempName = r.name;
                    tempName = rPath.Remove(rPath.LastIndexOf(tempName));
                    finalPath = tempName;
                }
                break;
            case CHANNEL.G:
                {
                    string tempName = g.name;
                    tempName = gPath.Remove(gPath.LastIndexOf(tempName));
                    finalPath = tempName;
                }
                break;
            case CHANNEL.B:
                {
                    string tempName = b.name;
                    tempName = bPath.Remove(bPath.LastIndexOf(tempName));
                    finalPath = tempName;
                }
                break;
            case CHANNEL.A:
                {
                    string tempName = a.name;
                    tempName = aPath.Remove(aPath.LastIndexOf(tempName));
                    finalPath = tempName;
                }
                break;
        }

        switch (imf)
        {
            case IMGFORMAT.PNG:
                {
                    path = finalPath + textureName + ".png";

                    if (path.Length != 0)
                    {
                        byte[] pngData = output.EncodeToPNG();
                        if (pngData != null)
                        {
                            File.WriteAllBytes(path, pngData);
                        }
                    }
                }
                break;
            case IMGFORMAT.TGA:
                {
                    path = finalPath + textureName + ".tga";

                    if (path.Length != 0)
                    {
                        byte[] pngTga = output.EncodeToTGA();
                        if (pngTga != null)
                        {
                            File.WriteAllBytes(path, pngTga);
                        }
                    }
                }
                break;
        }

        EditorUtility.DisplayProgressBar("Packing Texture", "Finishing", 0.85f);
        AssetDatabase.ImportAsset(path);

        Repaint();
        EditorUtility.ClearProgressBar();
    }

    private string GuessPath()
    {
        if (r != null)
        {
            string tempString = blackTexturePath + r.width.ToString() + ".png";
            return tempString;
        }
        if (g != null)
        {
            string tempString = blackTexturePath + g.width.ToString() + ".png";
            return tempString;
        }
        if (b != null)
        {
            string tempString = blackTexturePath + b.width.ToString() + ".png";
            return tempString;
        }
        if (a != null)
        {
            string tempString = blackTexturePath + a.width.ToString() + ".png";
            return tempString;
        }
        return string.Empty;
    }

    TextureFormat GetTextureFormat()
    {
        return tf switch
        {
            TEXFORMAT.Alpha8 => TextureFormat.Alpha8,
            TEXFORMAT.ARGB32 => TextureFormat.ARGB32,
            TEXFORMAT.ARGB4444 => TextureFormat.ARGB4444,
            TEXFORMAT.BC4 => TextureFormat.BC4,
            TEXFORMAT.BC5 => TextureFormat.BC5,
            TEXFORMAT.BC6H => TextureFormat.BC6H,
            TEXFORMAT.BC7 => TextureFormat.BC7,
            TEXFORMAT.BGRA32 => TextureFormat.BGRA32,
            TEXFORMAT.R16 => TextureFormat.R16,
            TEXFORMAT.R8 => TextureFormat.R8,
            TEXFORMAT.RFloat => TextureFormat.RFloat,
            TEXFORMAT.RG16 => TextureFormat.RG16,
            TEXFORMAT.RGB24 => TextureFormat.RGB24,
            TEXFORMAT.RGB565 => TextureFormat.RGB565,
            TEXFORMAT.RGBA32 => TextureFormat.RGBA32,
            TEXFORMAT.RGBA4444 => TextureFormat.RGBA4444,
            TEXFORMAT.RGBAFloat => TextureFormat.RGBAFloat,
            TEXFORMAT.RGBAHalf => TextureFormat.RGBAHalf,
            TEXFORMAT.RGFloat => TextureFormat.RGFloat,
            TEXFORMAT.RGHalf => TextureFormat.RGHalf,
            TEXFORMAT.RHalf => TextureFormat.RHalf,
            _ => TextureFormat.ARGB32,
        };
    }

    private void Swizzle()
    {
        switch (swizzleR)
        {
            case CHANNEL.R:
                for (int i = 0; i < rr.Length; i++)
                {
                    rList.Add(rr[i].r);
                }
                break;

            case CHANNEL.G:
                for (int i = 0; i < rr.Length; i++)
                {
                    rList.Add(rr[i].g);
                }
                break;

            case CHANNEL.B:
                for (int i = 0; i < rr.Length; i++)
                {
                    rList.Add(rr[i].b);
                }
                break;

            case CHANNEL.A:
                for (int i = 0; i < rr.Length; i++)
                {
                    rList.Add(rr[i].a);
                }
                break;

            default:
                for (int i = 0; i < rr.Length; i++)
                {
                    rList.Add(rr[i].r);
                }
                break;


        }

        switch (swizzleG)
        {
            case CHANNEL.R:
                for (int i = 0; i < gg.Length; i++)
                {
                    gList.Add(gg[i].r);
                }
                break;

            case CHANNEL.G:
                for (int i = 0; i < gg.Length; i++)
                {
                    gList.Add(gg[i].g);
                }
                break;

            case CHANNEL.B:
                for (int i = 0; i < gg.Length; i++)
                {
                    gList.Add(gg[i].b);
                }
                break;

            case CHANNEL.A:
                for (int i = 0; i < gg.Length; i++)
                {
                    gList.Add(gg[i].a);
                }
                break;

            default:
                for (int i = 0; i < gg.Length; i++)
                {
                    gList.Add(gg[i].r);
                }
                break;


        }

        switch (swizzleB)
        {
            case CHANNEL.R:
                for (int i = 0; i < bb.Length; i++)
                {
                    bList.Add(bb[i].r);
                }
                break;

            case CHANNEL.G:
                for (int i = 0; i < bb.Length; i++)
                {
                    bList.Add(bb[i].g);
                }
                break;

            case CHANNEL.B:
                for (int i = 0; i < bb.Length; i++)
                {
                    bList.Add(bb[i].b);
                }
                break;

            case CHANNEL.A:
                for (int i = 0; i < bb.Length; i++)
                {
                    bList.Add(bb[i].a);
                }
                break;

            default:
                for (int i = 0; i < bb.Length; i++)
                {
                    bList.Add(bb[i].r);
                }
                break;


        }

        switch (swizzleA)
        {
            case CHANNEL.R:
                for (int i = 0; i < aa.Length; i++)
                {
                    aList.Add(aa[i].r);
                }
                break;

            case CHANNEL.G:
                for (int i = 0; i < aa.Length; i++)
                {
                    aList.Add(aa[i].g);
                }
                break;

            case CHANNEL.B:
                for (int i = 0; i < aa.Length; i++)
                {
                    aList.Add(aa[i].b);
                }
                break;

            case CHANNEL.A:
                for (int i = 0; i < aa.Length; i++)
                {
                    aList.Add(aa[i].a);
                }
                break;

            default:
                for (int i = 0; i < aa.Length; i++)
                {
                    aList.Add(aa[i].r);
                }
                break;


        }
    }
}

public enum TEXFORMAT
{
    Alpha8 = TextureFormat.Alpha8,
    ARGB32 = TextureFormat.ARGB32,
    ARGB4444 = TextureFormat.ARGB4444,
    BC4 = TextureFormat.BC4,
    BC5 = TextureFormat.BC5,
    BC6H = TextureFormat.BC6H,
    BC7 = TextureFormat.BC7,
    BGRA32 = TextureFormat.BGRA32,
    R16 = TextureFormat.R16,
    R8 = TextureFormat.R8,
    RFloat = TextureFormat.RFloat,
    RG16 = TextureFormat.RG16,
    RGB24 = TextureFormat.RGB24,
    RGB565 = TextureFormat.RGB565,
    RGBA32 = TextureFormat.RGBA32,
    RGBA4444 = TextureFormat.RGBA4444,
    RGBAFloat = TextureFormat.RGBAFloat,
    RGBAHalf = TextureFormat.RGBAHalf,
    RGFloat = TextureFormat.RGFloat,
    RGHalf = TextureFormat.RGHalf,
    RHalf = TextureFormat.RHalf
}

public enum CHANNEL
{
    R,
    G,
    B,
    A
}

public enum IMGFORMAT
{
    PNG, TGA
}

public class SizeSelector : EditorWindow
{
    public string selectedChannel;

    private void OnGUI()
    {
        if (GUILayout.Button("64x64"))
        {
            EditorWindow window = GetWindow<ChannelPackerWindow>();
            string cmde = selectedChannel + "64";
            window.SendEvent(EditorGUIUtility.CommandEvent(cmde));
            Close();
        }
        if (GUILayout.Button("128x128"))
        {
            EditorWindow window = GetWindow<ChannelPackerWindow>();
            string cmde = selectedChannel + "128";
            window.SendEvent(EditorGUIUtility.CommandEvent(cmde));
            Close();
        }
        if (GUILayout.Button("256x256"))
        {
            EditorWindow window = GetWindow<ChannelPackerWindow>();
            string cmde = selectedChannel + "256";
            window.SendEvent(EditorGUIUtility.CommandEvent(cmde));
            Close();
        }
        if (GUILayout.Button("512x512"))
        {
            EditorWindow window = GetWindow<ChannelPackerWindow>();
            string cmde = selectedChannel + "512";
            window.SendEvent(EditorGUIUtility.CommandEvent(cmde));
            Close();
        }
        if (GUILayout.Button("1024x1024"))
        {
            EditorWindow window = GetWindow<ChannelPackerWindow>();
            string cmde = selectedChannel + "1024";
            window.SendEvent(EditorGUIUtility.CommandEvent(cmde));
            Close();
        }
        if (GUILayout.Button("2048x2048"))
        {
            EditorWindow window = GetWindow<ChannelPackerWindow>();
            string cmde = selectedChannel + "2048";
            window.SendEvent(EditorGUIUtility.CommandEvent(cmde));
            Close();
        }
    }
}