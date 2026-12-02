using UnityEngine;

public enum GameSound { Jump, Land, Shoot, EnemyShoot, Punch, Slash, Impact, Hurt, Click, Coin, Checkpoint, Upgrade, Death, Respawn, Victory }
public class GameAudioBank : ScriptableObject
{
    public AudioClip[] effects;
    public AudioClip[] music;
}
