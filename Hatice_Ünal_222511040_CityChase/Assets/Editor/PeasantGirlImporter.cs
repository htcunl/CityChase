#if UNITY_EDITOR
using UnityEditor;

public sealed class PeasantGirlImporter : AssetPostprocessor
{
    private const string TargetAssetPath = "Assets/Resources/CityChase/Pedestrians/PeasantGirlWalking.fbx";

    private void OnPreprocessModel()
    {
        if (assetPath != TargetAssetPath)
        {
            return;
        }

        if (assetImporter is not ModelImporter importer)
        {
            return;
        }

        importer.importAnimation = true;
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        importer.optimizeGameObjects = false;
        importer.isReadable = false;
    }
}
#endif
