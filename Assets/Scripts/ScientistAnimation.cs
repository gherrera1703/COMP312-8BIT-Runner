using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class ScientistAnimation : MonoBehaviour
{
    [SerializeField] private ScientistAnimationSet animationSet;
    private SpriteRenderer visual;
    private bool talking;
    private float talkingStarted;

    void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        visual.sprite = animationSet.standingIdle;
    }

    public void SetTalking(bool value)
    {
        if (talking == value) return;
        talking = value;
        talkingStarted = Time.time;
        visual.sprite = talking ? animationSet.StandingFrame(0f) : animationSet.standingIdle;
    }

    void Update()
    {
        if (talking) visual.sprite = animationSet.StandingFrame(Time.time - talkingStarted);
    }
}
