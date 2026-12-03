using System;
using UnityEngine;

public sealed class PlayerCharacterAnimationSet : ScriptableObject
{
    public enum Direction { Front, Back, Right, Left }

    [Serializable]
    public sealed class DirectionalFrames
    {
        [SerializeField] private Sprite[] front;
        [SerializeField] private Sprite[] back;
        [SerializeField] private Sprite[] right;
        [SerializeField] private Sprite[] left;

        public Sprite[] Get(Direction direction)
        {
            switch (direction)
            {
                case Direction.Back: return back;
                case Direction.Right: return right;
                case Direction.Left: return left;
                default: return front;
            }
        }
    }

    [SerializeField] private PlayerClass playerClass;
    public Sprite frontIdle;
    public bool drawsMeleeWeapon;
    public bool drawsRangedWeapon;
    [Min(0f)] public float groundedTurnSeconds = 0.1f;
    [Min(1f)] public float walkFramesPerSecond = 10f;
    [Min(1f)] public float jumpFramesPerSecond = 10f;
    [Min(1f)] public float attackFramesPerSecond = 24f;
    [Min(1f)] public float hurtFramesPerSecond = 12f;
    public DirectionalFrames walk;
    public DirectionalFrames jump;
    public DirectionalFrames unsheathe;
    public DirectionalFrames attackAndSheathe;
    public DirectionalFrames hurt;

    public PlayerClass Class => playerClass;
}
