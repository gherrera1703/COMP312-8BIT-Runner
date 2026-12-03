using UnityEngine;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using System.Collections.Generic;
using System.IO;

public static class CharacterSpriteSlicer
{
    [MenuItem("Tools/Characters/Fix Sprite Slicing")]
    public static void FixSpriteSlicing()
    {
        Slice("Assets/Sprites/Swordsman Character (4).png", 32);
        Slice("Assets/Sprites/Ranger Character (1).png", 32);
        Slice("Assets/Sprites/Brawler Character (2) (1).png", 32);
        Slice("Assets/Sprites/Boss Sprite.png", 48);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("All four character sprite sheets sliced.");
    }

    private static void Slice(string path, int cellSize)
    {
        TextureImporter importer =
            AssetImporter.GetAtPath(path) as TextureImporter;

        if (importer == null)
        {
            Debug.LogError("Sprite sheet not found: " + path);
            return;
        }

        // Preserve sharp pixel-art graphics.
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 32;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression =
            TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;

        TextureImporterSettings settings =
            new TextureImporterSettings();

        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);

        importer.SaveAndReimport();

        // Obtain the original image dimensions.
        importer.GetSourceTextureWidthAndHeight(
            out int width, out int height);

        var factories = new SpriteDataProviderFactories();
        factories.Init();

        var provider =
            factories.GetSpriteEditorDataProviderFromObject(importer);

        provider.InitSpriteEditorDataProvider();

        var rectangles = new List<SpriteRect>();
        var namePairs = new List<SpriteNameFileIdPair>();

        string characterName =
            Path.GetFileNameWithoutExtension(path).Split(' ')[0];

        int rows = height / cellSize;
        int columns = width / cellSize;

        // Slice from top to bottom and left to right.
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                string spriteName =
                    $"{characterName}_R{row:D2}_C{col:D2}";

                var sprite = new SpriteRect
                {
                    name = spriteName,

                    rect = new Rect(
                        col * cellSize,
                        height - (row + 1) * cellSize,
                        cellSize,
                        cellSize
                    ),

                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    spriteID = GUID.Generate()
                };

                rectangles.Add(sprite);

                namePairs.Add(
                    new SpriteNameFileIdPair(
                        sprite.name, sprite.spriteID));
            }
        }

        // Replace all previous slicing rectangles.
        provider.SetSpriteRects(rectangles.ToArray());

        var nameProvider =
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>();

        if (nameProvider != null)
        {
            nameProvider.SetNameFileIdPairs(namePairs);
        }

        provider.Apply();
        importer.SaveAndReimport();

        Debug.Log(
            characterName + ": Created " +
            rectangles.Count + " sprites (" +
            cellSize + "x" + cellSize + ")."
        );
    }
}
