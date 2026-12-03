using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Text;
using System.IO;

public static class SwordsmanFrameDiagnostic
{
    [MenuItem("Tools/Characters/Check Swordsman Frames")]
    public static void CheckFrames()
    {
        string path = "Assets/Sprites/Swordsman_Clean.png";

        var sprites = AssetDatabase
            .LoadAllAssetsAtPath(path)
            .OfType<Sprite>()
            .OrderByDescending(s => s.rect.y)
            .ThenBy(s => s.rect.x)
            .ToArray();

        var report = new StringBuilder();

        report.AppendLine("Total sprites: " + sprites.Length);
        report.AppendLine("");

        foreach (Sprite sprite in sprites)
        {
            Rect r = sprite.rect;

            int column = Mathf.RoundToInt(r.x / 32f);
            int row = Mathf.RoundToInt(
                (416f - r.y - r.height) / 32f
            );

            int frame = row * 12 + column + 1;

            report.AppendLine(
                "Frame " + frame +
                " | Name: " + sprite.name +
                " | X: " + r.x +
                " | Y: " + r.y +
                " | Width: " + r.width +
                " | Height: " + r.height
            );
        }

        string output = Path.Combine(
            System.Environment.GetFolderPath(
                System.Environment.SpecialFolder.Desktop
            ),
            "Swordsman_Frame_Report.txt"
        );

        File.WriteAllText(output, report.ToString());

        Debug.Log("Sprite report saved to: " + output);
    }
}
