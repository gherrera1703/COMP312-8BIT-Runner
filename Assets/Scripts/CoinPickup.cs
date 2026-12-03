using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private string coinId;
    [SerializeField] private SpriteRenderer coinArtwork;
    private CoinAnimationSet animationSet;
    private bool collected;
    private Vector3 restPosition;

    void Start()
    {
        restPosition = transform.position;
        if (MissionInventory.IsCollected(coinId)) gameObject.SetActive(false);
        else if (coinArtwork != null) animationSet = Resources.Load<CoinAnimationSet>("CoinAnimationSet");
    }

    void Update()
    {
        transform.position = restPosition + Vector3.up *
            (Mathf.Sin(Time.time * 3f + restPosition.x) * 0.08f);
        if (animationSet != null && animationSet.frames.Length > 0)
        {
            int frame = Mathf.FloorToInt(Time.time * animationSet.framesPerSecond + Mathf.Abs(restPosition.x));
            coinArtwork.sprite = animationSet.frames[frame % animationSet.frames.Length];
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        var progress = other.GetComponentInParent<PlayerProgress>();
        if (progress == null || !MissionInventory.TryCollectCoin(coinId)) return;
        collected = true;
        GameAudio.Play(GameSound.Coin);
        progress.AddCoin();
        FloatingFeedback.Show(transform.position, "+1", Color.yellow);
        gameObject.SetActive(false);
    }
}
