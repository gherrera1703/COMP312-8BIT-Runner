using UnityEngine;
using Direction = PlayerCharacterAnimationSet.Direction;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer), typeof(PlayerMovement))]
public sealed class PlayerCharacterAnimation : MonoBehaviour
{
    [SerializeField] private PlayerCharacterAnimationSet[] animationSets = new PlayerCharacterAnimationSet[0];

    private enum Pose { Idle, Walk, Jump, Attack, Hurt }

    private SpriteRenderer body;
    private PlayerMovement movement;
    private PlayerCharacterAnimationSet currentSet;
    private Sprite originalSprite;
    private bool originalFlipX;
    private Direction facing;
    private float groundedTurnUntil;
    private float airborneTurnUntil;
    private Pose locomotionPose;
    private Direction locomotionDirection;
    private float locomotionStarted;
    private Pose action;
    private Sprite[] actionFrames;
    private Sprite[] followThroughFrames;
    private float actionStarted;
    private float actionFrameRate;

    public bool DrawsOwnWeapon => currentSet != null && (currentSet.drawsMeleeWeapon || currentSet.drawsRangedWeapon);

    private bool RootFacesLeft => transform.localScale.x < 0f;
    private Direction SideDirection => RootFacesLeft ? Direction.Left : Direction.Right;

    void Awake()
    {
        body = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
        originalSprite = body.sprite;
        originalFlipX = body.flipX;
    }

    public void ApplyClass(PlayerClass playerClass)
    {
        currentSet = null;
        foreach (var set in animationSets)
        {
            if (set != null && set.Class == playerClass)
            {
                currentSet = set;
                break;
            }
        }
        ResetPresentation();
    }

    public void ResetPresentation()
    {
        action = Pose.Idle;
        actionFrames = null;
        followThroughFrames = null;
        facing = Direction.Front;
        groundedTurnUntil = 0f;
        airborneTurnUntil = 0f;
        locomotionPose = Pose.Idle;
        locomotionDirection = Direction.Front;
        locomotionStarted = Time.time;
        body.sprite = currentSet != null ? currentSet.frontIdle : originalSprite;
        body.flipX = currentSet != null ? RootFacesLeft : originalFlipX;
    }

    public void PlayAttack(float direction)
    {
        if (currentSet == null || !isActiveAndEnabled || ActionFrameIndex() < ActionLength())
            return;

        Direction artwork = direction < 0f ? Direction.Left : Direction.Right;
        StartAction(Pose.Attack, currentSet.unsheathe.Get(artwork),
            currentSet.attackAndSheathe.Get(artwork), currentSet.attackFramesPerSecond);
    }

    public void PlayHurt(float knockbackDirection)
    {
        if (currentSet == null || !isActiveAndEnabled) return;

        // These poses face the attacker and fall backwards, in the push direction.
        Direction artwork = Direction.Front;
        if (knockbackDirection != 0f)
            artwork = knockbackDirection > 0f ? Direction.Left : Direction.Right;
        StartAction(Pose.Hurt, currentSet.hurt.Get(artwork), null, currentSet.hurtFramesPerSecond);
    }

    private void StartAction(Pose pose, Sprite[] frames, Sprite[] followThrough, float frameRate)
    {
        action = pose;
        actionFrames = frames;
        followThroughFrames = followThrough;
        actionStarted = Time.time;
        actionFrameRate = Mathf.Max(1f, frameRate);
    }

    void LateUpdate()
    {
        if (currentSet == null) return;

        // The root still mirrors combat and child transforms. Cancel that mirror for the body only.
        body.flipX = RootFacesLeft;
        if (!movement.enabled) return;

        UpdateLocomotion();
        if (action == Pose.Attack || action == Pose.Hurt)
        {
            int frame = ActionFrameIndex();
            if (frame < ActionLength())
            {
                int firstCount = actionFrames?.Length ?? 0;
                body.sprite = frame < firstCount ? actionFrames[frame] : followThroughFrames[frame - firstCount];
                return;
            }
            action = Pose.Idle;
        }

        if (locomotionPose == Pose.Walk)
            DisplayLocomotion(currentSet.walk.Get(locomotionDirection), currentSet.walkFramesPerSecond, true);
        else if (locomotionPose == Pose.Jump)
            DisplayJump();
        else
        {
            var standingFrames = currentSet.walk.Get(locomotionDirection);
            body.sprite = locomotionDirection != Direction.Front && standingFrames != null && standingFrames.Length > 0
                ? standingFrames[0] : currentSet.frontIdle;
        }
    }

    private void UpdateLocomotion()
    {
        bool grounded = movement.IsGrounded;
        if (grounded) airborneTurnUntil = 0f;
        else groundedTurnUntil = 0f;

        if (movement.HasHorizontalInput && facing != SideDirection)
        {
            if (facing != Direction.Front)
            {
                if (grounded) groundedTurnUntil = Time.time + currentSet.groundedTurnSeconds;
                else airborneTurnUntil = Time.time + 1f / Mathf.Max(1f, currentSet.jumpFramesPerSecond);
            }
            facing = SideDirection;
        }

        Direction direction = facing;
        Pose pose;
        if (!grounded)
            pose = Pose.Jump;
        else if (Time.time < groundedTurnUntil)
        {
            pose = Pose.Idle;
            direction = Direction.Front;
        }
        else
            pose = movement.IsMovingHorizontally ? Pose.Walk : Pose.Idle;

        if (pose == locomotionPose && direction == locomotionDirection) return;
        if (pose != Pose.Jump || locomotionPose != Pose.Jump)
            locomotionStarted = Time.time;
        locomotionPose = pose;
        locomotionDirection = direction;
    }

    private void DisplayJump()
    {
        if (Time.time < airborneTurnUntil)
        {
            var frontFrames = currentSet.jump.Get(Direction.Front);
            if (frontFrames != null && frontFrames.Length > 0)
            {
                body.sprite = frontFrames[frontFrames.Length / 2];
                return;
            }
        }
        DisplayLocomotion(currentSet.jump.Get(locomotionDirection), currentSet.jumpFramesPerSecond, false);
    }

    private int ActionFrameIndex() => Mathf.FloorToInt((Time.time - actionStarted) * actionFrameRate);

    private int ActionLength() => (actionFrames?.Length ?? 0) + (followThroughFrames?.Length ?? 0);

    private void DisplayLocomotion(Sprite[] frames, float frameRate, bool loop)
    {
        if (frames == null || frames.Length == 0)
        {
            body.sprite = currentSet.frontIdle;
            return;
        }

        int index = Mathf.FloorToInt((Time.time - locomotionStarted) * Mathf.Max(1f, frameRate));
        body.sprite = frames[loop ? index % frames.Length : Mathf.Min(index, frames.Length - 1)];
    }
}
