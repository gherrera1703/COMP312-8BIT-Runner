using UnityEngine;

public sealed class ScientistAnimationSet : ScriptableObject
{
    public Sprite standingIdle;
    public Sprite[] standingTalk;
    public Sprite[] portraitTalk;
    [Min(1f)] public float standingFramesPerSecond = 6f;
    [Min(1f)] public float portraitFramesPerSecond = 6f;

    public Sprite StandingFrame(float elapsed) => FrameAt(standingTalk, elapsed, standingFramesPerSecond);
    public Sprite PortraitFrame(float elapsed) => FrameAt(portraitTalk, elapsed, portraitFramesPerSecond);

    private Sprite FrameAt(Sprite[] frames, float elapsed, float fps)
    {
        return frames == null || frames.Length == 0 ? standingIdle :
            frames[Mathf.FloorToInt(Mathf.Max(0f, elapsed) * Mathf.Max(1f, fps)) % frames.Length];
    }
}
