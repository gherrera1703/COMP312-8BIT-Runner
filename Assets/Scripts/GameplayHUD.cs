using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayHUD : MonoBehaviour
{
    public PlayerHealth health;
    public PlayerProgress progress;
    public TMP_Text stats;
    public TMP_Text notification;
    [SerializeField] private RawImage syringeIcon;
    [SerializeField, Min(0.01f)] private float syringeFrameSeconds = 0.20f;
    [SerializeField] private BossBloodSample bloodSample;
    private PlayerAttack attack;
    private bool syringeWasFilled;
    private float syringeAnimationStarted = float.NegativeInfinity;
    private int displayedSyringeFrame = -1;
    private const int FilledSyringeFrame = 4;
    private const float ControlsFadeSeconds = 0.5f;
    private CanvasGroup controlsGuide;
    private float controlsFadeStarted = float.PositiveInfinity;

    void Start()
    {
        if (health != null) attack = health.GetComponent<PlayerAttack>();
        syringeWasFilled = MissionInventory.HasBloodSample;
        SetSyringeFrame(syringeWasFilled ? FilledSyringeFrame : 0);
        if (gameObject.scene.name == "MainLevel" && attack != null && stats != null &&
            !MissionInventory.ControlsGuideCompleted && !MissionInventory.FundingReturn &&
            !MissionInventory.HasCompletedLevel(1))
            if (health.GetComponent<FirstLevelTutorial>() == null) ShowControlsGuide();
    }

    private void ShowControlsGuide()
    {
        var panel = new GameObject("Controls Guide", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        var panelRect = (RectTransform)panel.transform;
        panelRect.SetParent(stats.rectTransform.parent, false);
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0f, 0f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -8f);
        panelRect.sizeDelta = new Vector2(258f, 124f);
        var backdrop = panel.GetComponent<Image>();
        backdrop.color = new Color(0.02f, 0.04f, 0.08f, 0.96f);
        backdrop.raycastTarget = false;
        controlsGuide = panel.GetComponent<CanvasGroup>();
        controlsGuide.interactable = false;
        controlsGuide.blocksRaycasts = false;

        var label = new GameObject("Instructions", typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(panelRect, false);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(12f, 8f);
        label.rectTransform.offsetMax = new Vector2(-12f, -8f);
        label.font = stats.font;
        label.fontSize = 18f;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.TopLeft;
        label.raycastTarget = false;
        label.text = "<color=#33E6D9><b>CONTROLS</b></color>\nA / D or ← / → — Move\nSPACE — Jump\nJ — Attack\nESC — Pause";
        attack.AttackAccepted += DismissControlsGuide;
    }

    private void DismissControlsGuide()
    {
        attack.AttackAccepted -= DismissControlsGuide;
        MissionInventory.CompleteControlsGuide();
        controlsFadeStarted = Time.unscaledTime;
    }

    private void OnDestroy()
    {
        if (attack != null) attack.AttackAccepted -= DismissControlsGuide;
    }

    private void UpdateSyringe()
    {
        if (syringeIcon == null) return;

        bool filled = MissionInventory.HasBloodSample;
        if (filled != syringeWasFilled)
        {
            syringeWasFilled = filled;
            syringeAnimationStarted = filled ? Time.time : float.NegativeInfinity;
        }

        int frame = filled ? FilledSyringeFrame : 0;
        if (filled && !float.IsNegativeInfinity(syringeAnimationStarted))
        {
            float elapsed = (Time.time - syringeAnimationStarted) / Mathf.Max(0.01f, syringeFrameSeconds);
            frame = Mathf.Min(FilledSyringeFrame, Mathf.FloorToInt(elapsed));
        }

        SetSyringeFrame(frame);
    }

    private void SetSyringeFrame(int frame)
    {
        if (syringeIcon == null || displayedSyringeFrame == frame) return;
        displayedSyringeFrame = frame;
        // Use the main texture directly. The HUD stays independent of sprite sub-asset IDs.
        syringeIcon.uvRect = new Rect(frame % 2 * 0.5f, (2 - frame / 2) / 3f, 0.5f, 1f / 3f);
    }

    void Update()
    {
        if (controlsGuide != null && !float.IsPositiveInfinity(controlsFadeStarted))
        {
            controlsGuide.alpha = 1f - Mathf.Clamp01((Time.unscaledTime - controlsFadeStarted) / ControlsFadeSeconds);
            if (controlsGuide.alpha <= 0f) Destroy(controlsGuide.gameObject);
        }
        if (health == null || progress == null) return;
        UpdateSyringe();
        if (stats != null)
            stats.text = "HEALTH " + health.currentHealth + "/" + health.maxHealth +
                         "    LIVES " + health.LivesRemaining +
                         (progress.TotalCoins > 0 ? "    COINS " + progress.Coins + "/" + progress.TotalCoins : "") +
                         (progress.TotalCoins > 0 ? "    FUNDING " + MissionInventory.FundingCollected + "/" + MissionInventory.FundingRequired : "") +
                         "    " + (health.CheckpointIndex == 0 ? "START" : "CHECKPOINT " + health.CheckpointIndex) +
                         (attack == null ? "" : "\n" + attack.Class.ToString().ToUpperInvariant() +
                         (attack.HasSecretUpgrade ? "  SECRET LEVEL 3 - TRIPLE DAMAGE" : attack.IsUpgraded ? "  LEVEL 2 - UPGRADED" :
                             progress.TotalCoins > 0 ? "  LEVEL 1 - UPGRADE AT " + progress.UpgradeThreshold + " COINS" : "  LEVEL 1") +
                         (attack.Class != PlayerClass.Ranger ? "" : attack.IsUpgraded ? "    UNLIMITED AMMO" :
                         "    AMMO " + attack.RoundsRemaining + "/" + PlayerAttack.MagazineCapacity +
                         (attack.IsReloading ? " - RELOADING " + attack.ReloadRemaining.ToString("0.0") + "s" : "")));
        if (notification != null)
            notification.text = health.IsGameOver ? "" :
                bloodSample != null && bloodSample.CanCollect ? "[E] Collect blood sample" :
                Time.time < progress.MessageUntil ? progress.Message : "";
    }
}
