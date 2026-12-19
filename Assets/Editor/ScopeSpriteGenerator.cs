using System.IO;
using UnityEditor;
using UnityEngine;

public static class ScopeSpriteGenerator
{
    private const string OutputFolder = "Assets/UI/GeneratedSprites";

    [MenuItem("Tools/Last Pierce/Generate Scope Ring & Dot Sprites")]
    public static void GenerateSprites()
    {
        if (!AssetDatabase.IsValidFolder("Assets/UI"))
            AssetDatabase.CreateFolder("Assets", "UI");

        if (!AssetDatabase.IsValidFolder(OutputFolder))
            AssetDatabase.CreateFolder("Assets/UI", "GeneratedSprites");

        CreateRingSprite("ScopeRing_Thin", 512, 0.48f, 0.445f, 1.5f);
        CreateRingSprite("ScopeRing_Thick", 512, 0.48f, 0.37f, 2.0f);
        CreateDotSprite("ScopeDot", 128, 0.44f, 1.5f);

        AssetDatabase.Refresh();
        ConfigureAsSprite("ScopeRing_Thin");
        ConfigureAsSprite("ScopeRing_Thick");
        ConfigureAsSprite("ScopeDot");

        Debug.Log("Generated Ring & Dot sprites in " + OutputFolder);
    }

    private static void CreateRingSprite(string name, int size, float outerR, float innerR, float aaWidth)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float maxRadius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float distNorm = Mathf.Sqrt(dx * dx + dy * dy) / maxRadius;

                float outerAlpha = 1f - Mathf.SmoothStep(outerR - aaWidth / maxRadius, outerR + aaWidth / maxRadius, distNorm);
                float innerAlpha = Mathf.SmoothStep(innerR - aaWidth / maxRadius, innerR + aaWidth / maxRadius, distNorm);
                float alpha = Mathf.Clamp01(outerAlpha * innerAlpha);

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        File.WriteAllBytes(Path.Combine(OutputFolder, name + ".png"), tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void CreateDotSprite(string name, int size, float radius, float aaWidth)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float maxRadius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float distNorm = Mathf.Sqrt(dx * dx + dy * dy) / maxRadius;

                float alpha = 1f - Mathf.SmoothStep(radius - aaWidth / maxRadius, radius + aaWidth / maxRadius, distNorm);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alpha)));
            }
        }

        tex.Apply();
        File.WriteAllBytes(Path.Combine(OutputFolder, name + ".png"), tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void ConfigureAsSprite(string name)
    {
        string path = Path.Combine(OutputFolder, name + ".png").Replace("\\", "/");
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();
    }
}
