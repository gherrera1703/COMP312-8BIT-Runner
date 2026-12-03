using System;
using UnityEngine;

[Serializable]
public sealed class NarrativePage
{
    public string title;
    public string body;
}

[Serializable]
public sealed class NarrativeEvent
{
    public string id;
    public string[] messages;
}

[Serializable]
public sealed class NarrativeContent
{
    public const string IntroductionKey = "8BitRunner.IntroductionCompleted";
    public NarrativePage[] introduction;
    public NarrativePage[] conclusion;
    public NarrativeEvent[] events;

    public static NarrativeContent Load() =>
        JsonUtility.FromJson<NarrativeContent>(Resources.Load<TextAsset>("NarrativeContent").text);

    public string[] Messages(string id) => Array.Find(events, entry => entry.id == id)?.messages;
}
