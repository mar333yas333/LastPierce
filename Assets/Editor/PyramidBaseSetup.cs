#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// One-click setup so the pyramid looks like it does in Blender (URP).
/// Menu: Tools > Pyramid Base > Build Materials, Assign & Make Prefab
///
/// Needs in the project (anywhere):
///   PyramidBase.fbx
///   Hull_Albedo / Hull_Normal / Hull_MetalSmooth / Hull_Emission .png
///   Trim_Albedo / Trim_Normal / Trim_MetalSmooth .png
///   PyramidHalo.shader
/// </summary>
public static class PyramidBaseSetup
{
    const string OutDir = "Assets/PyramidBase";
    const string MatDir = OutDir + "/Materials";

    // Tweak these and run the menu item again.
    static readonly Color BallColor   = new Color(1.00f, 0.88f, 0.45f);
    const float BallEmission          = 10f;   // HDR intensity (use Bloom!)
    const float HullEmission          = 2.5f;
    const float HaloIntensity         = 2.0f;

    [MenuItem("Tools/Pyramid Base/Build Materials, Assign & Make Prefab")]
    public static void Run()
    {
        string fbx = Find("PyramidBase", "Model");
        if (fbx == null) { Debug.LogError("PyramidBase.fbx not found in project."); return; }

        var lit = Shader.Find("Universal Render Pipeline/Lit");
        var halo = Shader.Find("PyramidBase/GlowHalo");
        if (lit == null) { Debug.LogError("URP Lit shader not found - this script is for URP."); return; }
        if (halo == null) { Debug.LogError("PyramidHalo.shader missing from project."); return; }

        Directory.CreateDirectory(MatDir);
        AssetDatabase.Refresh();

        // ---- textures (correct import settings) ----
        var hAlb = Tex("Hull_Albedo",      false, true);
        var hNrm = Tex("Hull_Normal",      true,  false);
        var hMs  = Tex("Hull_MetalSmooth", false, false);
        var hEmi = Tex("Hull_Emission",    false, true);
        var tAlb = Tex("Trim_Albedo",      false, true);
        var tNrm = Tex("Trim_Normal",      true,  false);
        var tMs  = Tex("Trim_MetalSmooth", false, false);
        if (!hAlb || !hNrm || !hMs || !hEmi || !tAlb || !tNrm || !tMs)
        { Debug.LogError("One or more PyramidBase textures are missing."); return; }

        // ---- materials ----
        var mats = new Dictionary<string, Material>();
        mats["Mat_Pyramid_Hull"] = Save(Pbr(lit, "Mat_Pyramid_Hull", hAlb, hNrm, hMs, hEmi, Color.white * HullEmission));
        mats["Mat_Hull_Trim"]    = Save(Pbr(lit, "Mat_Hull_Trim",    tAlb, tNrm, tMs, null, Color.black));

        var caps = new Material(lit) { name = "Mat_Capsule_Caps" };
        caps.SetColor("_BaseColor", new Color(0.92f, 0.94f, 0.96f));
        caps.SetFloat("_Metallic", 0.2f); caps.SetFloat("_Smoothness", 0.65f);
        mats["Mat_Capsule_Caps"] = Save(caps);

        var glass = new Material(lit) { name = "Mat_Capsule_Glass" };
        glass.SetColor("_BaseColor", new Color(1f, 0.95f, 0.75f, 0.22f));
        glass.SetFloat("_Smoothness", 0.95f); glass.SetFloat("_Metallic", 0f);
        glass.EnableKeyword("_EMISSION");
        glass.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.45f) * 0.35f);
        MakeTransparent(glass);
        mats["Mat_Capsule_Glass"] = Save(glass);

        var ball = new Material(lit) { name = "Mat_Power_Ball" };
        ball.SetColor("_BaseColor", BallColor);
        ball.EnableKeyword("_EMISSION");
        ball.SetColor("_EmissionColor", BallColor * BallEmission);
        mats["Mat_Power_Ball"] = Save(ball);

        var haloMat = new Material(halo) { name = "Mat_Glow_Halo" };
        haloMat.SetColor("_Color", new Color(1f, 0.85f, 0.4f));
        haloMat.SetFloat("_Intensity", HaloIntensity);
        mats["Mat_Glow_Halo"] = Save(haloMat);

        // ---- remap materials onto the FBX by name ----
        var imp = (ModelImporter)AssetImporter.GetAtPath(fbx);
        imp.importCameras = false; imp.importLights = false; imp.addCollider = false;
        foreach (var kv in mats)
            imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kv.Key), kv.Value);
        imp.SaveAndReimport();

        // ---- prefab: colliders, shadow settings, hide proxy ----
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(model);

        bool proxyUsed = false;
        foreach (var t in inst.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Col_Hull_Convex")
            {
                // Collider proxy: keep the collider, never render it.
                var r = t.GetComponent<MeshRenderer>(); if (r) r.enabled = false;
                AddConvex(t.gameObject); proxyUsed = true;
            }
        }
        foreach (var t in inst.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Pyramid_Main_Mesh" && !proxyUsed) AddConvex(t.gameObject);
            if (t.name == "Apex_Platform") AddConvex(t.gameObject);

            var mr = t.GetComponent<MeshRenderer>();
            if (!mr) continue;
            bool isHalo = t.name.EndsWith("_Halo");
            bool isGlass = t.name.Contains("Cylinder_Glass") || t.name.Contains("Glass_Body");
            if (isHalo || isGlass)
            {
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

        string prefab = OutDir + "/PyramidBase.prefab";
        PrefabUtility.SaveAsPrefabAsset(inst, prefab);
        Object.DestroyImmediate(inst);
        AssetDatabase.SaveAssets();
        Debug.Log("PyramidBase ready: " + prefab + " (materials in " + MatDir + ")");
    }

    // ------------------------------------------------------------------
    static void AddConvex(GameObject go)
    {
        var mf = go.GetComponent<MeshFilter>();
        if (!mf || go.GetComponent<MeshCollider>()) return;
        var c = go.AddComponent<MeshCollider>();
        c.sharedMesh = mf.sharedMesh; c.convex = true;
    }

    static Material Pbr(Shader lit, string name, Texture2D alb, Texture2D nrm, Texture2D ms,
                        Texture2D emi, Color emiColor)
    {
        var m = new Material(lit) { name = name };
        m.SetTexture("_BaseMap", alb); m.SetColor("_BaseColor", Color.white);

        m.SetTexture("_BumpMap", nrm); m.SetFloat("_BumpScale", 1f); m.EnableKeyword("_NORMALMAP");

        m.SetTexture("_MetallicGlossMap", ms); m.EnableKeyword("_METALLICSPECGLOSSMAP");
        m.SetFloat("_Metallic", 1f);
        m.SetFloat("_Smoothness", 1f);
        m.SetFloat("_SmoothnessTextureChannel", 0f);        // 0 = Metallic Alpha

        if (emi != null)
        {
            m.SetTexture("_EmissionMap", emi);
            m.SetColor("_EmissionColor", emiColor);
            m.EnableKeyword("_EMISSION");
        }
        return m;
    }

    static void MakeTransparent(Material m)
    {
        m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
        m.SetFloat("_Cull", 0f);    m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent");
        m.renderQueue = (int)RenderQueue.Transparent;
        m.SetShaderPassEnabled("ShadowCaster", false);
    }

    static Texture2D Tex(string name, bool normal, bool srgb)
    {
        string p = Find(name, "Texture2D");
        if (p == null) return null;
        var ti = (TextureImporter)AssetImporter.GetAtPath(p);
        ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        ti.sRGBTexture = srgb;
        ti.alphaSource = TextureImporterAlphaSource.FromInput;
        ti.alphaIsTransparency = false;
        ti.mipmapEnabled = true; ti.anisoLevel = 8; ti.maxTextureSize = 2048;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }

    static Material Save(Material m)
    {
        string p = MatDir + "/" + m.name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (existing != null)
        {
            EditorUtility.CopySerialized(m, existing);
            Object.DestroyImmediate(m);
            return existing;
        }
        AssetDatabase.CreateAsset(m, p);
        return m;
    }

    static string Find(string name, string type)
    {
        foreach (var guid in AssetDatabase.FindAssets(name + " t:" + type))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(p) == name) return p;
        }
        return null;
    }
}
#endif
