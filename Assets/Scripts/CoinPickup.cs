using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    private bool collected;
    private Vector3 restPosition;
    private CoinAnimationSet animationSet;
    private SpriteRenderer visual;

    void Start()
    {
        restPosition = transform.position;
        visual = GetComponent<SpriteRenderer>();
        animationSet = Resources.Load<CoinAnimationSet>("CoinAnimationSet");
    }

    void Update()
    {
        transform.position = restPosition + Vector3.up *
            (Mathf.Sin(Time.time * 3f + restPosition.x) * 0.08f);
        if (visual != null && animationSet != null && animationSet.frames.Length > 0)
        {
            int frame = Mathf.FloorToInt(Time.time * animationSet.framesPerSecond + Mathf.Abs(restPosition.x));
            visual.sprite = animationSet.frames[frame % animationSet.frames.Length];
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        var progress = other.GetComponentInParent<PlayerProgress>();
        if (progress == null) return;
        collected = true;
        GameAudio.Play(GameSound.Coin);
        progress.AddCoin();
        FloatingFeedback.Show(transform.position, "+1", Color.yellow);
        gameObject.SetActive(false);
    }
}
