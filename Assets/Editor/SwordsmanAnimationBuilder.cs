using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static class SwordsmanAnimationBuilder
{
    private const string FrameFolder =
        "Assets/Sprites/Frames/Swordsman";

    private const string AnimationFolder =
        "Assets/Sprites/Animations/Swordsman";

    [MenuItem("Tools/Characters/Create Swordsman Animations")]
    public static void BuildAnimations()
    {
        // IDLE
        CreateClip("Idle_Front", 1, 1, 1, false);

        // WALKING
        CreateClip("Walk_Front", 1, 6, 10, true);
        CreateClip("Walk_Back", 8, 14, 10, true);
        CreateClip("Walk_Right", 16, 22, 10, true);
        CreateClip("Walk_Left", 24, 30, 10, true);

        // UNSHEATHING SWORD
        CreateClip("Unsheathe_Front", 32, 36, 14, false);
        CreateClip("Unsheathe_Back", 38, 42, 14, false);
        CreateClip("Unsheathe_Right", 44, 48, 14, false);
        CreateClip("Unsheathe_Left", 50, 54, 14, false);

        // ATTACKING AND SHEATHING SWORD
        CreateClip("Attack_Front", 56, 64, 14, false);
        CreateClip("Attack_Back", 66, 74, 14, false);
        CreateClip("Attack_Right", 76, 84, 14, false);
        CreateClip("Attack_Left", 86, 93, 14, false);

        // JUMPING
        CreateClip("Jump_Front", 95, 101, 10, false);
        CreateClip("Jump_Back", 103, 111, 10, false);
        CreateClip("Jump_Right", 113, 118, 10, false);
        CreateClip("Jump_Left", 120, 125, 10, false);

        // RECEIVING DAMAGE
        CreateClip("Hurt_Front", 127, 133, 12, false);
        CreateClip("Hurt_Back", 135, 140, 12, false);
        CreateClip("Hurt_Right", 142, 147, 12, false);
        CreateClip("Hurt_Left", 149, 154, 12, false);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Swordsman animation generation finished. Check for any errors.");
    }

    private static void CreateClip(
        string name,
        int first,
        int last,
        float fps,
        bool loop)
    {
        var keys = new List<ObjectReferenceKeyframe>();

        // Load individual PNG files in numerical order.
        for (int number = first; number <= last; number++)
        {
            string spritePath =
                FrameFolder + "/Swordsman_" +
                number.ToString("D3") + ".png";

            Sprite sprite =
                AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);

            // Stop if a required sprite is missing.
            if (sprite == null)
            {
                Debug.LogError(
                    name + ": Missing sprite " + spritePath
                );
                return;
            }

            // Confirm that each sprite is exactly 32 x 32.
            if (sprite.rect.width != 32 ||
                sprite.rect.height != 32)
            {
                Debug.LogError(
                    name + ": Incorrect sprite dimensions: " +
                    spritePath
                );
                return;
            }

            // Assign the sprite to its animation timestamp.
            keys.Add(new ObjectReferenceKeyframe
            {
                time = keys.Count / fps,
                value = sprite
            });
        }

        // Hold the final frame for its full duration.
        keys.Add(new ObjectReferenceKeyframe
        {
            time = keys.Count / fps,
            value = keys[keys.Count - 1].value
        });

        string path =
            AnimationFolder + "/" + name + ".anim";

        // Update existing clips rather than duplicating them.
        AnimationClip clip =
            AssetDatabase.LoadAssetAtPath<AnimationClip>(path);

        bool isNew = clip == null;

        if (isNew)
            clip = new AnimationClip();

        clip.frameRate = fps;

        // Connect animation frames to the Sprite Renderer.
        EditorCurveBinding binding = new EditorCurveBinding
        {
            path = "",
            type = typeof(SpriteRenderer),
            propertyName = "m_Sprite"
        };

        AnimationUtility.SetObjectReferenceCurve(
            clip,
            binding,
            keys.ToArray()
        );

        // Enable looping only for walking animations.
        var settings =
            AnimationUtility.GetAnimationClipSettings(clip);

        settings.loopTime = loop;

        AnimationUtility.SetAnimationClipSettings(
            clip,
            settings
        );

        if (isNew)
            AssetDatabase.CreateAsset(clip, path);

        EditorUtility.SetDirty(clip);

        Debug.Log(
            "Created: " + name +
            " | Frames: " + (last - first + 1) +
            " | FPS: " + fps
        );
    }
}
