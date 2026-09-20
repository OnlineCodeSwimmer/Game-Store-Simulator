using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class ApplyBlenderShelfFix
{
    private const string FixedModelPath = "Assets/Prefab/Shelf/Blender/Cube016_Flat_Blender.fbx";
    private const string OriginalPrefabPath =
        "Assets/DownloadSource/Object/Low Poly Store Shelves and Supermarket Rack Pack free low-poly 3d model/Cube.016.prefab";
    private const string CompletionMarkerPath =
        "Assets/Prefab/Shelf/Blender/Cube016_Original_Overwritten.txt";

    static ApplyBlenderShelfFix()
    {
        EditorApplication.delayCall += ApplyOnce;
    }

    [MenuItem("Tools/Codex/Apply Blender Shelf Fix To Original")]
    private static void ApplyOnce()
    {
        if (File.Exists(CompletionMarkerPath))
            return;

        try
        {
            AssetDatabase.ImportAsset(
                FixedModelPath,
                ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);

            var meshes = AssetDatabase.LoadAllAssetsAtPath(FixedModelPath).OfType<Mesh>().ToArray();
            var fixedShelfMesh = meshes.FirstOrDefault(mesh => mesh.name == "Cube017_Flat");
            if (fixedShelfMesh == null)
                throw new InvalidOperationException(
                    "Cube017_Flat was not found. Imported meshes: " +
                    string.Join(", ", meshes.Select(mesh => mesh.name)));

            var root = PrefabUtility.LoadPrefabContents(OriginalPrefabPath);
            try
            {
                var shelfFilter = root.GetComponentsInChildren<MeshFilter>(true)
                    .FirstOrDefault(filter => filter.gameObject.name == "Cube.017");
                if (shelfFilter == null)
                    throw new InvalidOperationException("The original Cube.017 MeshFilter was not found.");

                shelfFilter.sharedMesh = fixedShelfMesh;
                EditorUtility.SetDirty(shelfFilter);
                PrefabUtility.SaveAsPrefabAsset(root, OriginalPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            File.WriteAllText(
                CompletionMarkerPath,
                "Cube.016 now uses the Blender-repaired Cube017_Flat mesh.\n" +
                "The original prefab backup remains in Assets/Prefab/Shelf/Backup/Cube016_Original.prefab.\n");
            AssetDatabase.ImportAsset(CompletionMarkerPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Applied Blender shelf mesh to the original Cube.016 prefab.");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
