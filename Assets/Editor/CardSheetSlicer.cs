using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class CardSheetSlicer
{
    [MenuItem("Tools/Slice Card Sheets")]
    private static void Slice()
    {
        var folders = new[] { "Assets/Art/Cards/RPG" };

        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", folders))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string name = Path.GetFileNameWithoutExtension(path);
            if (!name.Contains("_Card_")) continue;

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            // The card with the text panel, third in the top row
            var card = new SpriteRect
            {
                name = name,
                rect = new Rect(208, 160, 80, 128),
                alignment = SpriteAlignment.Center,
                spriteID = GUID.Generate()
            };
            provider.SetSpriteRects(new[] { card });

            var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            names.SetNameFileIdPairs(new[] { card }
                .Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));

            provider.Apply();
            importer.SaveAndReimport();
        }
    }
}
