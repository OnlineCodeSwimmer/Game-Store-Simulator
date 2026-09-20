using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class ApplyBlenderShelfFixScale100
{
    private const string FixedModelPath = "Assets/Prefab/Shelf/Blender/Cube016_Flat_Blender.fbx";
    private const string OriginalPrefabPath =
        "Assets/DownloadSource/Object/Low Poly Store Shelves and Supermarket Rack Pack free low-poly 3d model/Cube.016.prefab";
    private const string CompletionMarkerPath =
        "Assets/Prefab/Shelf/Blender/Cube016_Original_Overwritten_Scale100.txt";

    static ApplyBlenderShelfFixScale100()
    {
        EditorApplication.delayCall += ApplyOnce;
    }

    [MenuItem("Tools/Codex/Apply Blender Shelf Fix At Original Scale")]
    private static void ApplyOnce()
    {
        if (File.Exists(CompletionMarkerPath))
            return;

        try
        {
            var importer = AssetImporter.GetAtPath(FixedModelPath) as ModelImporter;
            if (importer == null)
                throw new InvalidOperationException("The Blender FBX ModelImporter was not found.");

            importer.globalScale = 100f;
            importer.useFileScale = true;
            importer.SaveAndReimport();

            var fixedShelfMesh = AssetDatabase.LoadAllAssetsAtPath(FixedModelPath)
                .OfType<Mesh>()
                .FirstOrDefault(mesh => mesh.name == "Cube017_Flat");
            if (fixedShelfMesh == null)
                throw new InvalidOperationException("Cube017_Flat was not found after reimport.");

            var root = PrefabUtility.LoadPrefabContents(OriginalPrefabPath);
            try
            {
                var shelfFilter = root.GetComponentsInChildren<MeshFilter>(true)
                    .FirstOrDefault(filter => filter.gameObject.name == "Cube.017");
                if (shelfFilter == null || shelfFilter.sharedMesh == null)
                    throw new InvalidOperationException("The original Cube.017 MeshFilter was not found.");

                var originalSize = shelfFilter.sharedMesh.bounds.size;
                var fixedSize = fixedShelfMesh.bounds.size;
                var xRatio = fixedSize.x / originalSize.x;
                var yRatio = fixedSize.y / originalSize.y;
                var zRatio = fixedSize.z / originalSize.z;
                if (xRatio < 0.9f || xRatio > 1.1f || yRatio < 0.9f || yRatio > 1.1f || zRatio < 0.9f || zRatio > 1.1f)
                    throw new InvalidOperationException(
                        $"Scale validation failed. Original={originalSize}, Fixed={fixedSize}, " +
                        $"Ratios=({xRatio:F4}, {yRatio:F4}, {zRatio:F4}).");

                shelfFilter.sharedMesh = fixedShelfMesh;
                EditorUtility.SetDirty(shelfFilter);
                PrefabUtility.SaveAsPrefabAsset(root, OriginalPrefabPath);

                File.WriteAllText(
                    CompletionMarkerPath,
                    "Applied Cube017_Flat to Cube.016 with Unity import Global Scale 100.\n" +
                    $"Original mesh bounds: {originalSize}\n" +
                    $"Fixed mesh bounds: {fixedSize}\n" +
                    $"Bounds ratios: ({xRatio:F4}, {yRatio:F4}, {zRatio:F4})\n");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            AssetDatabase.ImportAsset(CompletionMarkerPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Applied Blender shelf mesh to Cube.016 at the validated original scale.");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
