using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class BossAnimation : MonoBehaviour
{
    private enum Pose { Idle, Attack, Hurt, Dying, Dead }

    [SerializeField] private BossAnimationSet animationSet;
    [SerializeField, Min(0.1f)] private float phaseOneWarmUpFrameDuration = 0.2f;
    [SerializeField, Min(0.05f)] private float phaseTwoWarmUpFrameDuration = 1f / 6f;

    public const int PhaseOneFireSlot = 3;
    public const int PhaseTwoFirstFireSlot = 4;
    public const int PhaseTwoSecondFireSlot = 7;
    public const int PhaseTwoLastFireSlot = 10;

    private SpriteRenderer visual;
    private Pose pose;
    private Sprite[] frames;
    private float framesPerSecond;
    private float startedAt;
    private int frameIndex;
    private float phaseTwoHold;
    private float nextAttackFrameAt;
    private bool phaseTwoAttack;
    private Action<int> attackCue;
    private bool? pendingHurtPhaseTwo;

    public bool IsAttacking => pose == Pose.Attack;
    public bool DeathFinished => pose == Pose.Dead;

    public void HoldDead()
    {
        pose = Pose.Dead;
        attackCue = null;
        pendingHurtPhaseTwo = null;
        visual.sprite = animationSet.dead;
    }

    void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        ResetToIdle();
    }

    public void ResetToIdle()
    {
        if (pose == Pose.Dying || pose == Pose.Dead) return;
        pose = Pose.Idle;
        attackCue = null;
        pendingHurtPhaseTwo = null;
        visual.sprite = animationSet.idle;
    }

    public float PhaseTwoShotSpacing(float requested) =>
        Mathf.Max(requested, 3f / Mathf.Max(1f, animationSet.phaseTwoAttackFps));

    public void PlayAttack(bool phaseTwo, Action<int> cue, float shotSpacing = 0f)
    {
        if (pose == Pose.Dying || pose == Pose.Dead || IsAttacking) return;
        attackCue = cue;
        phaseTwoAttack = phaseTwo;
        Play(Pose.Attack, phaseTwo ? animationSet.phaseTwoAttack : animationSet.phaseOneAttack,
            phaseTwo ? animationSet.phaseTwoAttackFps : animationSet.phaseOneAttackFps);
        phaseTwoHold = phaseTwo ? PhaseTwoShotSpacing(shotSpacing) - 3f / framesPerSecond : 0f;
        nextAttackFrameAt = startedAt + AttackFrameDuration(0);
    }

    public void PlayHurt(bool phaseTwo)
    {
        if (pose == Pose.Dying || pose == Pose.Dead) return;
        if (IsAttacking)
        {
            pendingHurtPhaseTwo = phaseTwo;
            return;
        }
        Play(Pose.Hurt, phaseTwo ? animationSet.phaseTwoHurt : animationSet.phaseOneHurt,
            phaseTwo ? animationSet.phaseTwoHurtFps : animationSet.phaseOneHurtFps);
    }

    public void PlayDeath()
    {
        if (pose == Pose.Dying || pose == Pose.Dead) return;
        attackCue = null;
        pendingHurtPhaseTwo = null;
        Play(Pose.Dying, animationSet.death, animationSet.deathFps);
    }

    private void Play(Pose next, Sprite[] sequence, float fps)
    {
        pose = next;
        frames = sequence;
        framesPerSecond = Mathf.Max(1f, fps);
        startedAt = Time.time;
        frameIndex = 0;
        visual.sprite = frames[0];
        if (pose == Pose.Attack) attackCue?.Invoke(0);
    }

    void Update()
    {
        if (pose == Pose.Idle || pose == Pose.Dead) return;

        if (pose == Pose.Attack)
        {
            AdvanceAttack();
            return;
        }

        int elapsedFrames = Mathf.FloorToInt((Time.time - startedAt) * framesPerSecond);
        frameIndex = Mathf.Min(elapsedFrames, frames.Length - 1);
        visual.sprite = frames[frameIndex];
        if (elapsedFrames < frames.Length) return;
        FinishPlayback();
    }

    private float AttackFrameDuration(int slot)
    {
        float normal = 1f / framesPerSecond;
        if (!phaseTwoAttack)
            return slot == 1 || slot == 2 ? Mathf.Max(normal, phaseOneWarmUpFrameDuration) : normal;
        if (slot >= 1 && slot <= 3) return Mathf.Max(normal, phaseTwoWarmUpFrameDuration);
        return slot == PhaseTwoFirstFireSlot || slot == PhaseTwoSecondFireSlot ? normal + phaseTwoHold : normal;
    }

    public static bool IsPhaseTwoFireSlot(int slot) =>
        slot == PhaseTwoFirstFireSlot || slot == PhaseTwoSecondFireSlot || slot == PhaseTwoLastFireSlot;

    private void AdvanceAttack()
    {
        while (Time.time >= nextAttackFrameAt)
        {
            if (frameIndex == frames.Length - 1)
            {
                FinishPlayback();
                return;
            }

            frameIndex++;
            visual.sprite = frames[frameIndex];
            // A hitch can delay a shot, but it cannot compress the gap to the next shot.
            if (phaseTwoAttack && IsPhaseTwoFireSlot(frameIndex))
                nextAttackFrameAt = Time.time;
            nextAttackFrameAt += AttackFrameDuration(frameIndex);
            attackCue?.Invoke(frameIndex);
        }
    }

    private void FinishPlayback()
    {
        if (pose == Pose.Dying)
        {
            pose = Pose.Dead;
            visual.sprite = animationSet.dead;
        }
        else if (pendingHurtPhaseTwo.HasValue)
        {
            bool phaseTwo = pendingHurtPhaseTwo.Value;
            pendingHurtPhaseTwo = null;
            attackCue = null;
            pose = Pose.Idle;
            PlayHurt(phaseTwo);
        }
        else
            ResetToIdle();
    }
}
