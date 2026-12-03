using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FirstLevelTutorial : MonoBehaviour
{
    private static bool dismissed;
    private GameObject canvasRoot;
    private GameObject panel;
    private TMP_Text heading;
    private TMP_Text message;
    private PlayerHealth health;
    private PlayerMovement movement;
    private PlayerAttack attack;
    private PlayerProgress progress;
    private float startingX;
    private int stage;
    private float shownAt;
    private int jumpBaseline;
    private int attackBaseline;
    public int Stage => stage;
    public bool IsDismissed => dismissed;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSession() { dismissed = false; }
    void Start()
    {
        health = GetComponent<PlayerHealth>();movement = GetComponent<PlayerMovement>();attack = GetComponent<PlayerAttack>();progress = GetComponent<PlayerProgress>();
        startingX = transform.position.x;
        canvasRoot = new GameObject("Tutorial Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasRoot.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;canvasRoot.GetComponent<Canvas>().sortingOrder = 80;
        var scaler = canvasRoot.GetComponent<CanvasScaler>();scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution = new Vector2(1280,720);scaler.matchWidthOrHeight = .5f;
        panel = new GameObject("Tutorial Prompt",typeof(RectTransform),typeof(Image));panel.transform.SetParent(canvasRoot.transform,false);
        var rect = panel.GetComponent<RectTransform>();rect.anchorMin = rect.anchorMax = new Vector2(.5f,0f);rect.pivot = new Vector2(.5f,0f);rect.sizeDelta = new Vector2(1040,116);rect.anchoredPosition = new Vector2(0,210);
        panel.GetComponent<Image>().color = new Color(.025f,.055f,.1f,.95f);
        heading = Text("Lesson Heading",new Vector2(20,76),new Vector2(840,28),22,new Color(.3f,1f,.9f));
        message = Text("Lesson",new Vector2(20,15),new Vector2(830,56),20,Color.white);
        var skip = new GameObject("Skip Tutorial",typeof(RectTransform),typeof(Image),typeof(Button));skip.transform.SetParent(panel.transform,false);
        var sr = skip.GetComponent<RectTransform>();sr.anchorMin = sr.anchorMax = new Vector2(1,0);sr.pivot = new Vector2(1,0);sr.anchoredPosition = new Vector2(-20,20);sr.sizeDelta = new Vector2(130,38);
        skip.GetComponent<Image>().color = new Color(.12f,.36f,.4f);
        var label = new GameObject("Label",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(skip.transform,false);
        var lr = label.GetComponent<RectTransform>();lr.anchorMin = Vector2.zero;lr.anchorMax = Vector2.one;lr.offsetMin = lr.offsetMax = Vector2.zero;
        var text = label.GetComponent<TextMeshProUGUI>();text.font = heading.font;text.text = "SKIP";text.fontSize = 20;text.alignment = TextAlignmentOptions.Center;text.raycastTarget = false;
        skip.GetComponent<Button>().onClick.AddListener(()=>{GameAudio.Play(GameSound.Click);dismissed = true;});
        ShowStage();
    }
    TMP_Text Text(string name, Vector2 position, Vector2 size, float fontSize, Color color)
    {
        var go = new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(panel.transform,false);
        var rect = go.GetComponent<RectTransform>();rect.anchorMin = rect.anchorMax = Vector2.zero;rect.pivot = Vector2.zero;rect.anchoredPosition = position;rect.sizeDelta = size;
        var text = go.GetComponent<TextMeshProUGUI>();text.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");text.fontSize = fontSize;text.color = color;text.raycastTarget = false;return text;
    }
    void Update()
    {
        if (panel == null) return;
        bool visible = !dismissed && !health.IsGameOver && Time.timeScale > 0f && ClassSelection.HasSelection;
        panel.SetActive(visible);
        if (!visible || Time.time - shownAt < 1.5f) return;
        bool advance = stage == 0 ? Mathf.Abs(transform.position.x-startingX)>1.5f : stage == 1 ? movement.JumpCount>jumpBaseline : stage == 2 ? attack.AttackCount>attackBaseline : stage == 3 ? progress.Coins>0 : stage == 4 ? health.CheckpointIndex>0 : stage == 5 ? attack.IsUpgraded : stage == 6 && transform.position.x > 90f;
        if (advance) { stage++;if(stage>6){dismissed = true;return;}ShowStage(); }
    }
    void ShowStage()
    {
        string[] titles={"MOVE","JUMP","COMBAT","COINS","CHECKPOINTS","LEVEL UP","YOUR GOAL"};
        string combat = attack.Class == PlayerClass.Ranger ? "Press J to shoot. You have 10 rounds, then a 5-second reload." : attack.Class == PlayerClass.Fighter ? "Press J to punch. Get close to enemies and hit them hard." : "Press J to slash. Your sword reaches farther than a punch.";
        string[] lessons={"A / D or LEFT / RIGHT move. Follow the platforms toward the right.","Press SPACE to jump. Move while jumping to cross gaps. Falling costs a life.",combat,"Collect gold coins as you travel. They count toward your class upgrade.","Touch a glowing teal beacon to save a respawn point. You have 3 lives.","Collect "+progress.UpgradeThreshold+" coins to upgrade once in this level. Your class gains a stronger ability.","Enter the glowing portal to finish. Collect EVERY coin in all 3 main levels to unlock the secret dungeon."};
        heading.text = (stage+1)+" / 7   "+titles[stage];message.text = lessons[stage];shownAt = Time.time;
    }
    public static void RestartCurrent()
    {
        dismissed = false;
        var tutorial = Object.FindAnyObjectByType<FirstLevelTutorial>();
        if(tutorial!=null){tutorial.stage=0;tutorial.startingX=tutorial.transform.position.x;tutorial.jumpBaseline=tutorial.movement.JumpCount;tutorial.attackBaseline=tutorial.attack.AttackCount;tutorial.ShowStage();}
    }
    void OnDestroy() { if(canvasRoot!=null)Destroy(canvasRoot); }
}
