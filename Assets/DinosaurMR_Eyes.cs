using System.IO;
using UnityEditor;
using UnityEngine;

public static class DinoEyeTextureGenerator
{
    private const string OutputFolder = "Assets/Textures";
    private const string PrimaryTexturePath = "Assets/Textures/Pachy_AmberGreenBrown_Eye.png";
    private const string TargetMaterialName = "PachycephalasaurusEyesTEAL";

    private struct EyePreset
    {
        public string id;
        public float seed;
        public Color baseDark;
        public Color irisSecondary;
        public Color irisHighlight;
        public Color collarColor;
        public Color accentColor;
        public float accentStrength;
        public float collarStrength;
    }

    private static readonly EyePreset[] Presets =
    {
        new EyePreset
        {
            id = "EmeraldCollar",
            seed = 11f,
            baseDark = new Color(0.45f, 0.21f, 0.06f, 1f),
            irisSecondary = new Color(0.42f, 0.82f, 0.24f, 1f),
            irisHighlight = new Color(1.00f, 0.78f, 0.16f, 1f),
            collarColor = new Color(0.08f, 0.86f, 0.44f, 1f),
            accentColor = new Color(0.16f, 0.56f, 0.72f, 1f),
            accentStrength = 0.55f,
            collarStrength = 0.82f
        },
        new EyePreset
        {
            id = "GlacierTeal",
            seed = 37f,
            baseDark = new Color(0.12f, 0.28f, 0.36f, 1f),
            irisSecondary = new Color(0.20f, 0.68f, 0.74f, 1f),
            irisHighlight = new Color(0.82f, 0.96f, 1.00f, 1f),
            collarColor = new Color(0.12f, 0.90f, 0.68f, 1f),
            accentColor = new Color(0.24f, 0.48f, 0.95f, 1f),
            accentStrength = 0.68f,
            collarStrength = 0.72f
        },
        new EyePreset
        {
            id = "AmberMoss",
            seed = 83f,
            baseDark = new Color(0.42f, 0.20f, 0.05f, 1f),
            irisSecondary = new Color(0.54f, 0.76f, 0.18f, 1f),
            irisHighlight = new Color(1.00f, 0.66f, 0.12f, 1f),
            collarColor = new Color(0.28f, 0.82f, 0.22f, 1f),
            accentColor = new Color(0.14f, 0.44f, 0.54f, 1f),
            accentStrength = 0.32f,
            collarStrength = 0.74f
        },
        new EyePreset
        {
            id = "SunsetCopper",
            seed = 129f,
            baseDark = new Color(0.36f, 0.09f, 0.05f, 1f),
            irisSecondary = new Color(0.88f, 0.34f, 0.12f, 1f),
            irisHighlight = new Color(1.00f, 0.78f, 0.28f, 1f),
            collarColor = new Color(0.18f, 0.84f, 0.52f, 1f),
            accentColor = new Color(0.35f, 0.52f, 0.86f, 1f),
            accentStrength = 0.28f,
            collarStrength = 0.65f
        },
        new EyePreset
        {
            id = "ForestJade",
            seed = 211f,
            baseDark = new Color(0.06f, 0.22f, 0.12f, 1f),
            irisSecondary = new Color(0.16f, 0.62f, 0.32f, 1f),
            irisHighlight = new Color(0.84f, 0.92f, 0.34f, 1f),
            collarColor = new Color(0.32f, 0.96f, 0.62f, 1f),
            accentColor = new Color(0.12f, 0.55f, 0.78f, 1f),
            accentStrength = 0.48f,
            collarStrength = 0.85f
        },
        new EyePreset
        {
            id = "RoyalCobalt",
            seed = 307f,
            baseDark = new Color(0.08f, 0.12f, 0.34f, 1f),
            irisSecondary = new Color(0.22f, 0.48f, 0.92f, 1f),
            irisHighlight = new Color(0.75f, 0.92f, 1.00f, 1f),
            collarColor = new Color(0.12f, 0.88f, 0.58f, 1f),
            accentColor = new Color(0.55f, 0.82f, 0.98f, 1f),
            accentStrength = 0.60f,
            collarStrength = 0.70f
        }
    };

    [MenuItem("Tools/Dinosaur/Generate Amber Green-Brown Eye Texture")]
    public static void Generate()
    {
        var tex = BuildEyeTexture(Presets[0]);
        SaveAndImportPng(PrimaryTexturePath, tex, uncompressed: true);

        var importedTex = AssetDatabase.LoadAssetAtPath<Texture2D>(PrimaryTexturePath);
        var mat = FindExactMaterial(TargetMaterialName);
        if (mat != null && importedTex != null)
        {
            ApplyTextureToMaterial(mat, importedTex);
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
            Debug.Log($"Saved and assigned {PrimaryTexturePath} -> {AssetDatabase.GetAssetPath(mat)}");
        }
        else
        {
            Debug.LogWarning($"Saved {PrimaryTexturePath}, but could not find material '{TargetMaterialName}'.");
        }
    }

    [MenuItem("Tools/Dinosaur/Generate Eye Variants (Batch)")]
    public static void GenerateVariantsBatch()
    {
        EnsureFolder(OutputFolder);

        foreach (var preset in Presets)
        {
            string path = $"{OutputFolder}/Pachy_Eye_{preset.id}.png";
            var tex = BuildEyeTexture(preset);
            SaveAndImportPng(path, tex, uncompressed: false);
        }

        AssetDatabase.Refresh();
        Debug.Log($"Generated {Presets.Length} eye color variants in {OutputFolder}.");
    }

    [MenuItem("Tools/Dinosaur/Generate Random Eye Variant")]
    public static void GenerateRandomVariant()
    {
        EnsureFolder(OutputFolder);

        float seed = Random.Range(1000f, 99999f);
        float baseHue = Random.value;
        var randomPreset = new EyePreset
        {
            id = $"Random_{Mathf.RoundToInt(seed)}",
            seed = seed,
            baseDark = Color.HSVToRGB(baseHue, 0.75f, 0.25f),
            irisSecondary = Color.HSVToRGB((baseHue + 0.14f) % 1f, 0.72f, 0.72f),
            irisHighlight = Color.HSVToRGB((baseHue + 0.05f) % 1f, 0.55f, 0.98f),
            collarColor = Color.HSVToRGB((baseHue + 0.33f) % 1f, 0.85f, 0.90f),
            accentColor = Color.HSVToRGB((baseHue + 0.56f) % 1f, 0.72f, 0.85f),
            accentStrength = Random.Range(0.25f, 0.70f),
            collarStrength = Random.Range(0.60f, 0.90f)
        };

        string path = $"{OutputFolder}/Pachy_Eye_{randomPreset.id}.png";
        var tex = BuildEyeTexture(randomPreset);
        SaveAndImportPng(path, tex, uncompressed: true);

        AssetDatabase.Refresh();
        Debug.Log($"Generated random eye variant: {path}");
    }

    [MenuItem("Tools/Dinosaur/Generate Eye Variants + Materials")]
    public static void GenerateVariantsWithMaterials()
    {
        var baseMat = FindExactMaterial(TargetMaterialName);
        if (baseMat == null)
        {
            Debug.LogWarning($"Could not find base material '{TargetMaterialName}'.");
            return;
        }

        string baseMatDir = Path.GetDirectoryName(AssetDatabase.GetAssetPath(baseMat))?.Replace("\\", "/") ?? OutputFolder;
        EnsureFolder(OutputFolder);

        foreach (var preset in Presets)
        {
            string texPath = $"{OutputFolder}/Pachy_Eye_{preset.id}.png";
            var tex = BuildEyeTexture(preset);
            SaveAndImportPng(texPath, tex, uncompressed: false);

            var importedTex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            string matPath = $"{baseMatDir}/{TargetMaterialName}_{preset.id}.mat";

            var copyMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (copyMat == null)
            {
                copyMat = new Material(baseMat);
                AssetDatabase.CreateAsset(copyMat, matPath);
            }

            if (importedTex != null)
            {
                ApplyTextureToMaterial(copyMat, importedTex);
                EditorUtility.SetDirty(copyMat);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"Generated {Presets.Length} PNGs and matching materials in {baseMatDir}.");
    }

    [MenuItem("Tools/Dinosaur/Debug Eye Material")]
    public static void DebugEyeMaterial()
    {
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(PrimaryTexturePath);
        string[] guids = AssetDatabase.FindAssets($"{TargetMaterialName} t:Material");

        Debug.Log($"Tex: {(tex ? AssetDatabase.GetAssetPath(tex) : "NULL")}, Mats found: {guids.Length}");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;

            var baseMap = mat.HasProperty("_BaseMap") ? mat.GetTexture("_BaseMap") : null;
            var mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
            float smoothness = mat.HasProperty("_Smoothness") ? mat.GetFloat("_Smoothness") : -1f;
            Color specColor = mat.HasProperty("_SpecColor") ? mat.GetColor("_SpecColor") : Color.black;

            Debug.Log(
                $"Mat: {path} | Shader: {mat.shader.name} | _BaseMap: {(baseMap ? baseMap.name : "NULL")} | " +
                $"_MainTex: {(mainTex ? mainTex.name : "NULL")} | Smoothness: {smoothness:0.00} | _SpecColor: {specColor}"
            );
        }
    }

    private static Texture2D BuildEyeTexture(EyePreset p)
    {
        const int size = 512;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = size * 0.5f;

        Color pupilBlack = new Color(0.03f, 0.03f, 0.03f, 1f);
        Color outerRim = new Color(0.07f, 0.04f, 0.03f, 1f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x - half) / half;
                float ny = (y - half) / half;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                float angle = Mathf.Atan2(ny, nx);

                float spokes = 0.5f + 0.5f * Mathf.Sin(angle * 28f + Mathf.PerlinNoise(x * 0.03f + p.seed, y * 0.03f + p.seed) * 6f);
                float noise = Mathf.PerlinNoise(x * 0.04f + p.seed + 3.1f, y * 0.04f + p.seed + 7.4f);
                float accentNoise = Mathf.PerlinNoise(x * 0.018f + p.seed + 19.3f, y * 0.018f + p.seed + 4.7f);

                Color iris = Color.Lerp(p.baseDark, p.irisSecondary, Mathf.SmoothStep(0.25f, 0.75f, noise));
                iris = Color.Lerp(iris, p.irisHighlight, spokes * 0.65f);

                float accentMask = Mathf.SmoothStep(0.46f, 0.82f, accentNoise);
                float radialFade = Mathf.SmoothStep(0.30f, 0.46f, r) * (1f - Mathf.SmoothStep(0.76f, 0.90f, r));
                iris = Color.Lerp(iris, p.accentColor, accentMask * radialFade * p.accentStrength);

                float collarBand = Mathf.Exp(-Mathf.Pow((r - 0.31f) / 0.055f, 2f));
                float collarFiber = 0.75f + 0.25f * spokes;
                iris = Color.Lerp(iris, p.collarColor, collarBand * collarFiber * p.collarStrength);

                Color col;
                if (r < 0.22f)
                    col = pupilBlack;
                else if (r < 0.26f)
                    col = Color.Lerp(pupilBlack, iris, (r - 0.22f) / 0.04f);
                else if (r < 0.82f)
                    col = iris;
                else if (r < 0.96f)
                    col = Color.Lerp(iris, outerRim, (r - 0.82f) / 0.14f);
                else
                    col = outerRim;

                col.a = 1f;
                tex.SetPixel(x, y, col);
            }
        }

        tex.Apply(false, false);
        return tex;
    }

    private static void SaveAndImportPng(string path, Texture2D tex, bool uncompressed)
    {
        string dir = Path.GetDirectoryName(path);
        EnsureFolder(dir);

        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        if (AssetImporter.GetAtPath(path) is TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = uncompressed
                ? TextureImporterCompression.Uncompressed
                : TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
        }
    }

    private static void ApplyTextureToMaterial(Material mat, Texture2D tex)
    {
        Undo.RecordObject(mat, "Assign Eye Texture");
        if (mat.HasProperty("_BaseMap"))
            mat.SetTexture("_BaseMap", tex);
        if (mat.HasProperty("_MainTex"))
            mat.SetTexture("_MainTex", tex);
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", Color.white);
        if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", Color.white);

        mat.mainTextureScale = Vector2.one;
        mat.mainTextureOffset = Vector2.zero;

        if (mat.HasProperty("_SpecGlossMap"))
            mat.SetTexture("_SpecGlossMap", null);
        if (mat.HasProperty("_SpecColor"))
            mat.SetColor("_SpecColor", new Color(0.25f, 0.25f, 0.25f, 1f));
        if (mat.HasProperty("_Smoothness"))
            mat.SetFloat("_Smoothness", 0.30f);
        if (mat.HasProperty("_BumpMap"))
            mat.SetTexture("_BumpMap", null);
        if (mat.HasProperty("_BumpScale"))
            mat.SetFloat("_BumpScale", 0f);
    }

    private static void EnsureFolder(string folder)
    {
        if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
            Directory.CreateDirectory(folder);
    }

    private static Material FindExactMaterial(string exactName)
    {
        string[] guids = AssetDatabase.FindAssets($"{exactName} t:Material");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var candidate = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (candidate != null && candidate.name == exactName)
                return candidate;
        }
        return null;
    }
}