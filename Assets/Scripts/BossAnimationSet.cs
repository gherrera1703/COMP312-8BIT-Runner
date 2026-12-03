using UnityEngine;

public sealed class BossAnimationSet : ScriptableObject
{
    public Sprite idle;
    public Sprite[] phaseOneAttack;
    public Sprite[] phaseTwoAttack;
    public Sprite[] phaseOneHurt;
    public Sprite[] phaseTwoHurt;
    public Sprite[] death;
    public Sprite dead;
    [Min(1f)] public float phaseOneAttackFps = 10f;
    [Min(1f)] public float phaseTwoAttackFps = 20f;
    [Min(1f)] public float phaseOneHurtFps = 12f;
    [Min(1f)] public float phaseTwoHurtFps = 12f;
    [Min(1f)] public float deathFps = 8f;
}
