using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

[DefaultExecutionOrder(100)]
public class GameFlow : MonoBehaviour
{
    public TMP_FontAsset font;
    public Sprite titleBackdrop;
    private bool choosingArena;
    [SerializeField] private ScientistAnimationSet scientistPortrait;
    [SerializeField, Min(1f)] private float dialogueWordsPerMinute = 165f;
    [SerializeField, Min(0f)] private float dialogueExtraSeconds = 1.25f;
    [SerializeField, Min(0.1f)] private float dialogueMinimumSeconds = 3.5f;
    private NarrativeContent narrative;
    private ScientistDialogue dialogue;
    private bool arrivalChecked;
    private BossHealth boss;
    private bool bossVictoryChecked;
    [SerializeField] private bool scientistConclusion;
    [SerializeField] private string completionHeading;
    public bool IsPaused { get; private set; }
    public bool HasWon { get; private set; }
    public bool UsesScientistConclusion => scientistConclusion;
    private bool laboratoryConversation;
    private Canvas canvas;
    private GameObject page;
    private PlayerHealth health;
    private PlayerProgress progress;
    private LevelInfo level;
    private bool loading;
    private bool choosingClass;
    private static bool returningToMenu;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetMenuRoute() => returningToMenu = false;

    void Start()
    {
        Time.timeScale = 1f;
        level = FindAnyObjectByType<LevelInfo>();
        health = FindAnyObjectByType<PlayerHealth>();
        progress = FindAnyObjectByType<PlayerProgress>();
        if (font == null) font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        var root = new GameObject("Game Menus", typeof(RectTransform), typeof(Canvas),
            typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        var scaler = root.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        if (FindAnyObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        if (health == null)
        {
            bool showIntroduction = !returningToMenu && gameObject.scene.name == "TitleScreen" &&
                PlayerPrefs.GetInt(NarrativeContent.IntroductionKey, 0) == 0;
            returningToMenu = false;
            if (showIntroduction)
                ShowStory(NarrativeContent.Load().introduction, () =>
                {
                    PlayerPrefs.SetInt(NarrativeContent.IntroductionKey, 1);
                    PlayerPrefs.Save();
                    ShowTitle();
                });
            else ShowTitle();
        }
        else
        {
            CreateDialogue();
            if (level.levelNumber == CampaignProgress.BossLevel)
            {
                boss = FindAnyObjectByType<BossHealth>();
                if (boss != null && MissionInventory.BossDefeated)
                {
                    boss.RestoreCorpse();
                    foreach (var enemy in FindObjectsByType<EnemyHealth>())
                        if (enemy != boss) enemy.gameObject.SetActive(false);
                }
            }
            var gameOver = FindAnyObjectByType<GameOverController>();
            if (gameOver != null)
                Button(gameOver.panel.transform, "MAIN MENU", -205, GoToTitle);
            progress.Notify("LEVEL " + level.levelNumber + "  /  " + level.levelTitle, 3f);
            if (!ClassSelection.HasSelection) ShowClassSelection(level.levelNumber);
        }
    }

    void Update()
    {
        if (health == null) return;
        if (health.IsGameOver)
        {
            dialogue?.Cancel();
            return;
        }
        if (!arrivalChecked && ClassSelection.HasSelection && !choosingClass)
        {
            arrivalChecked = true;
            MissionInventory.EnterLevel(level.levelNumber);
            QueueArrival();
        }
        CheckBossVictory();
        if (HasWon || choosingClass || choosingArena || laboratoryConversation) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused) Resume();
            else ShowPause();
        }
    }

    private void CreateDialogue()
    {
        if (scientistPortrait == null) return;
        narrative = NarrativeContent.Load();
        var panel = new GameObject("Dr. Lal Communication", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        panel.transform.SetParent(canvas.transform, false);
        var rect = (RectTransform)panel.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(0f, 76f);
        rect.sizeDelta = new Vector2(880f, 116f);
        var backdrop = panel.GetComponent<UnityEngine.UI.Image>();
        backdrop.color = new Color(0.02f, 0.04f, 0.08f, 0.96f);
        backdrop.raycastTarget = false;

        var iconObject = new GameObject("Portrait", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        iconObject.transform.SetParent(panel.transform, false);
        var icon = iconObject.GetComponent<UnityEngine.UI.Image>();
        icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        icon.rectTransform.anchoredPosition = new Vector2(-380f, 0f);
        icon.rectTransform.sizeDelta = new Vector2(96f, 96f);
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        var speaker = Label(panel.transform, "DR. LAL", 36, 22, new Vector2(730, 28),
            new Color(0.2f, 0.9f, 0.85f));
        var body = Label(panel.transform, "", -11, 21, new Vector2(730, 70), Color.white);
        speaker.rectTransform.anchoredPosition += Vector2.right * 46f;
        body.rectTransform.anchoredPosition += Vector2.right * 46f;
        speaker.alignment = TextAlignmentOptions.Left;
        body.alignment = TextAlignmentOptions.MidlineLeft;
        body.richText = true;
        body.enableAutoSizing = true;
        body.fontSizeMin = 15;
        body.fontSizeMax = 21;
        dialogue = gameObject.AddComponent<ScientistDialogue>();
        dialogue.Initialize(panel, body, icon, scientistPortrait,
            dialogueWordsPerMinute, dialogueExtraSeconds, dialogueMinimumSeconds);
    }

    private void QueueArrival()
    {
        switch (level.levelNumber)
        {
            case 1: QueueDialogue(MissionInventory.FundingReturn ? "fundingReturn" : "level1"); break;
            case 2: if (!MissionInventory.FundingReturn) QueueDialogue("level2"); break;
            case 3: if (!MissionInventory.FundingReturn) QueueDialogue("level3"); break;
            case CampaignProgress.BossLevel: if (!MissionInventory.BossDefeated) QueueDialogue("bossArrival"); break;
            case CampaignProgress.LaboratoryLevel: QueueDialogue("laboratory"); break;
        }
    }

    private void QueueDialogue(string id)
    {
        if (dialogue != null && MissionInventory.TryMarkDialogue(id))
            dialogue.Enqueue(narrative.Messages(id));
    }

    private void CheckBossVictory()
    {
        if (bossVictoryChecked || boss == null || !boss.DeathFinished || dialogue == null ||
            MissionInventory.BossVictoryDialogueFinished) return;
        bossVictoryChecked = true;
        dialogue.Enqueue(narrative.Messages(MissionInventory.FundingComplete ? "bossFunded" : "bossUnfunded"),
            MissionInventory.CompleteBossVictoryDialogue);
    }

    void NewPage(string heading, string subtitle = "")
    {
        if (page != null)
        {
            page.SetActive(false);
            Destroy(page);
        }
        page = new GameObject("Menu Page", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        page.transform.SetParent(canvas.transform, false);
        var rect = page.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        page.GetComponent<UnityEngine.UI.Image>().color = new Color(0.02f, 0.04f, 0.08f, 0.96f);
        Label(page.transform, heading, 220, 52, new Vector2(1100, 90), new Color(0.2f, 0.9f, 0.85f));
        if (!string.IsNullOrEmpty(subtitle)) Label(page.transform, subtitle, 125, 23, new Vector2(1100, 90), Color.white);
    }

    TMP_Text Label(Transform parent, string text, float y, float size, Vector2 dimensions, Color color)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = new Vector2(0, y);
        r.sizeDelta = dimensions;
        var label = go.GetComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontSize = size;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    void Button(Transform parent, string caption, float y, UnityEngine.Events.UnityAction action, bool enabled = true)
    {
        var go = new GameObject(caption, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = new Vector2(0, y);
        r.sizeDelta = new Vector2(520, 58);
        var image = go.GetComponent<UnityEngine.UI.Image>();
        image.color = enabled ? new Color(0.15f, 0.8f, 0.75f) : new Color(0.22f, 0.26f, 0.32f);
        var button = go.GetComponent<UnityEngine.UI.Button>();
        button.targetGraphic = image;
        button.interactable = enabled;
        button.onClick.AddListener(() => { GameAudio.Play(GameSound.Click); action(); });
        Label(go.transform, caption, 0, 24, new Vector2(500, 54), enabled ? new Color(0.02f, 0.05f, 0.09f) : Color.gray);
    }

    private void ShowStory(NarrativePage[] pages, System.Action finished, int index = 0)
    {
        NarrativePage story = pages[index];
        NewPage(story.title);
        var body = Label(page.transform, story.body, 15, 30, new Vector2(920, 290), Color.white);
        body.enableAutoSizing = true;
        body.fontSizeMin = 20;
        body.fontSizeMax = 30;
        Label(page.transform, $"{index + 1} / {pages.Length}", -245, 18,
            new Vector2(180, 32), Color.white);
        bool last = index == pages.Length - 1;
        bool advanced = false;
        Button(page.transform, last ? "MAIN MENU" : "CONTINUE", -175, () =>
        {
            if (advanced) return;
            advanced = true;
            if (last) finished();
            else ShowStory(pages, finished, index + 1);
        });
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/8BIT Runner/Reset First-Launch Introduction")]
    private static void ResetIntroduction()
    {
        PlayerPrefs.DeleteKey(NarrativeContent.IntroductionKey);
        PlayerPrefs.Save();
    }
#endif

    public void ShowTitle()
    {
        NewPage("", "");
        page.AddComponent<TitleScreenView>().Build(font, titleBackdrop,
            () => { MissionInventory.StartNewMission(); LoadLevel(1); },
            ShowLevelSelect, ShowControls, ShowSound, Quit,
            MissionInventory.HasSavedMission ? (UnityEngine.Events.UnityAction)ContinueMission : null);
    }

    private void ContinueMission()
    {
        if (!MissionInventory.Restore()) return;
        if (MissionInventory.IsCompleted)
        {
            ShowStory(NarrativeContent.Load().conclusion, ShowTitle);
            return;
        }
        int destination = MissionInventory.ActiveLevel;
        if (!CampaignProgress.CanEnter(destination)) destination = 1;
        if (ClassSelection.HasSelection) Load(CampaignProgress.Scenes[destination - 1]);
        else ShowClassSelection(destination);
    }

    public void ShowClassSelection(int targetLevel)
    {
        choosingClass = true;
        if (health != null) Time.timeScale = 0f;
        NewPage("CHOOSE YOUR CLASS", "One upgrade at half the coins in each level. Attack with J.");
        Button(page.transform, "RANGER - GUN / 20 DAMAGE", 45, () => ChooseClass(PlayerClass.Ranger, targetLevel));
        Button(page.transform, "FIGHTER - FISTS / 30 DAMAGE", -25, () => ChooseClass(PlayerClass.Fighter, targetLevel));
        Button(page.transform, "SWORDSMAN - SWORD / 30 DAMAGE", -95, () => ChooseClass(PlayerClass.Swordsman, targetLevel));
        Label(page.transform, "Ranger upgrade: faster shots, longer range, no reload\nFighter upgrade: 60 damage, faster punches, double knockback\nSwordsman upgrade: faster slashes, shockwaves", -205, 22, new Vector2(1000, 115), Color.white);
        Button(page.transform, "MAIN MENU", -270, GoToTitle);
    }

    void ChooseClass(PlayerClass choice, int targetLevel)
    {
        ClassSelection.Choose(choice);
        MissionInventory.SelectClass(choice);
        bool selectingInLevel = health != null && level != null && targetLevel == level.levelNumber;
        if (selectingInLevel)
            Load(gameObject.scene.name);
        else if (CampaignProgress.CanEnter(targetLevel))
            Load(CampaignProgress.Scenes[targetLevel - 1]);
    }

    public void ShowLevelSelect()
    {
        if (health == null) MissionInventory.Restore();
        string coins = "Perfect clears: " + (CampaignProgress.IsPerfect(1) ? "1 " : "- ") +
            (CampaignProgress.IsPerfect(2) ? "2 " : "- ") + (CampaignProgress.IsPerfect(3) ? "3" : "-");
        NewPage("CHOOSE A LEVEL", coins + "\nThe Vault requires all 100 Stage 1-3 coins and clears in this mission.");
        for (int i = 1; i <= CampaignProgress.Scenes.Length; i++)
        {
            int chosen = i;
            bool unlocked = CampaignProgress.CanEnter(i);
            string caption = "LEVEL " + i + ": " + CampaignProgress.Titles[i - 1];
            if (!unlocked)
                caption += i == CampaignProgress.LaboratoryLevel && CampaignProgress.IsUnlocked(i)
                    ? "  [FUNDING AND SAMPLE REQUIRED]" : "  [LOCKED]";
            else if (i < CampaignProgress.LaboratoryLevel && CampaignProgress.IsPerfect(i)) caption += "  [ALL COINS]";
            Button(page.transform, caption, 95 - (i - 1) * 55, () => LoadLevel(chosen), unlocked);
        }
        Button(page.transform, "MAIN MENU", -265, GoToTitle);
    }

    public void ShowControls()
    {
        NewPage("HOW TO PLAY");
        Label(page.transform,
            "A / D or arrows: move     SPACE: jump     J: class attack\nE: collect blood sample     ESC: pause     R: try again after Game Over\n\nCyan flags save checkpoints. Each death costs one life.\nHalf the coins = one class upgrade per level.\nCollected coins and earned level upgrades survive retries.\n\nFinish the main levels to reach the boss. All main-level coins unlock The Vault. Perfect clears are saved.",
            10, 25, new Vector2(1080, 310), Color.white);
        Button(page.transform, "BACK", -220, health == null ? (UnityEngine.Events.UnityAction)ShowTitle : ShowPause);
    }

    public void ShowPause()
    {
        if (health == null || health.IsGameOver || HasWon) return;
        IsPaused = true;
        Time.timeScale = 0f;
        NewPage("PAUSED", "LEVEL " + level.levelNumber + "  /  " + level.levelTitle);
        Button(page.transform, "RESUME", 60, Resume);
        Button(page.transform, "CONTROLS", -5, ShowControls);
        Button(page.transform, "SOUND", -70, ShowSound);
        if (level.levelNumber == 1) Button(page.transform, "REPLAY TUTORIAL", -135, () => { FirstLevelTutorial.RestartCurrent();Resume(); });
        Button(page.transform, "RESTART LEVEL", -200, RestartLevel);
        Button(page.transform, "MAIN MENU", -265, GoToTitle);
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (page != null) { page.SetActive(false); Destroy(page); }
    }

    public bool TryStartLaboratoryConversation(Transform scientist)
    {
        if (!scientistConclusion || laboratoryConversation || HasWon || dialogue == null) return false;
        if (!CampaignProgress.CanEnter(CampaignProgress.LaboratoryLevel))
        {
            progress.Notify("Recover all research funding and the blood sample first.");
            return false;
        }

        laboratoryConversation = true;
        var follow = FindAnyObjectByType<CameraFollow>();
        if (follow != null)
        {
            Vector3 position = follow.transform.position;
            position.x = (scientist.position.x + health.transform.position.x) * 0.5f;
            follow.LockAt(position);
        }

        AddConversationBoundary(scientist.position + Vector3.left * 4.1f);
        AddConversationBoundary(scientist.position + Vector3.right * 1.0f);
        var standing = scientist.GetComponentInChildren<ScientistAnimation>();
        dialogue.Enqueue(narrative.Messages("finalConversation"), () =>
        {
            if (standing != null) standing.SetTalking(false);
            HasWon = true;
            MissionInventory.CompleteLevel(level.levelNumber);
            MissionInventory.CompleteMission();
            if (MissionInventory.IsPersistent)
                CampaignProgress.RecordCompletion(level.levelNumber, 0, 0);
            StartCoroutine(FadeToConclusion());
        }, () =>
        {
            if (standing != null) standing.SetTalking(true);
        });
        return true;
    }

    private static void AddConversationBoundary(Vector3 position)
    {
        var boundary = new GameObject("Conversation Boundary", typeof(BoxCollider2D));
        boundary.layer = LayerMask.NameToLayer("Ignore Raycast");
        boundary.transform.position = position;
        boundary.GetComponent<BoxCollider2D>().size = new Vector2(0.3f, 24f);
    }

    private System.Collections.IEnumerator FadeToConclusion()
    {
        var cover = new GameObject("Conclusion Fade", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        cover.transform.SetParent(canvas.transform, false);
        var rect = (RectTransform)cover.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var image = cover.GetComponent<UnityEngine.UI.Image>();
        const float fadeDuration = 1.2f;
        for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
        {
            image.color = new Color(0f, 0f, 0f, elapsed / fadeDuration);
            yield return null;
        }
        image.color = Color.black;
        Time.timeScale = 0f;
        ShowStory(narrative.conclusion, GoToTitle);
        Destroy(cover);
    }

    public void CompleteLevel()
    {
        if (HasWon || health == null || health.IsGameOver) return;
        if (level.levelNumber == CampaignProgress.VaultLevel)
        {
            EnterShuMission();
            return;
        }
        HasWon = true;
        IsPaused = false;
        MissionInventory.CompleteLevel(level.levelNumber);
        if (MissionInventory.IsPersistent)
            CampaignProgress.RecordCompletion(level.levelNumber, progress.Coins, progress.TotalCoins);
        ShowVictoryScreen();
    }

    void ShowVictoryScreen()
    {
        GameAudio.Play(GameSound.Victory);
        Time.timeScale = 0f;
        string heading = !string.IsNullOrEmpty(completionHeading) ? completionHeading :
            scientistConclusion ? "THE LABORATORY COMPLETE!" : "LEVEL " + level.levelNumber + " COMPLETE!";
        string result = scientistConclusion ? "You reached the scientist and completed the final level." :
            "Coins " + progress.Coins + "/" + progress.TotalCoins + "     Lives remaining " + health.LivesRemaining;
        if (!scientistConclusion && progress.TotalCoins > 0)
            result += progress.Coins >= progress.TotalCoins ? "\nPerfect clear saved!" : "\nReplay to find the missing coins.";
        bool afterBoss = level.levelNumber == CampaignProgress.BossLevel;
        bool afterReturn = level.levelNumber == 3 && MissionInventory.FundingReturn;
        if ((afterBoss || afterReturn) && !MissionInventory.FundingComplete)
            result += $"\nResearch funding incomplete. Coins remaining: {MissionInventory.RemainingFunding}.";
        NewPage(heading, result);
        if (level.levelNumber < 3)
            Button(page.transform, "NEXT LEVEL", 20, () => LoadLevel(level.levelNumber + 1));
        else if (afterBoss || afterReturn)
        {
            int destination = afterBoss
                ? (CampaignProgress.CanEnter(CampaignProgress.LaboratoryLevel) ? CampaignProgress.LaboratoryLevel : 1)
                : CampaignProgress.FundingDestination();
            if (destination == 1)
                Button(page.transform, "RETURN FOR FUNDING", 20, () =>
                {
                    MissionInventory.BeginFundingReturn();
                    LoadLevel(1);
                });
            else if (destination == CampaignProgress.BossLevel)
                Button(page.transform, "REVISIT BOSS LEVEL", 20, () => LoadLevel(destination));
            else
                Button(page.transform, "ENTER THE LABORATORY", 20, () => LoadLevel(destination));
        }
        else if (level.levelNumber == 3 && CampaignProgress.CanEnter(CampaignProgress.VaultLevel))
            Button(page.transform, "ENTER THE VAULT", 20, () => LoadLevel(CampaignProgress.VaultLevel));
        else Button(page.transform, "LEVEL SELECT", 20, ShowLevelSelect);
        if (CampaignProgress.CanEnter(CampaignProgress.VaultLevel) && level.levelNumber != CampaignProgress.VaultLevel && level.levelNumber != 3)
            Button(page.transform, "ENTER THE VAULT", -60, () => LoadLevel(CampaignProgress.VaultLevel));
        Button(page.transform, "REPLAY LEVEL", -140, RestartLevel);
        Button(page.transform, "MAIN MENU", -220, GoToTitle);
    }

    public void LoadLevel(int number)
    {
        if (!CampaignProgress.CanEnter(number)) return;
        if (health == null || !ClassSelection.HasSelection) { ShowClassSelection(number); return; }
        Load(CampaignProgress.Scenes[number - 1]);
    }
    public void EnterShuMission()
    {
        if (loading || HasWon || health == null || health.IsGameOver ||
            level.levelNumber != CampaignProgress.VaultLevel) return;
        MissionInventory.CompleteLevel(CampaignProgress.VaultLevel);
        if (MissionInventory.IsPersistent)
            CampaignProgress.RecordCompletion(CampaignProgress.VaultLevel, progress.Coins, progress.TotalCoins);
        HasWon = true;
        LoadLevel(CampaignProgress.BossLevel);
    }
    public void RestartLevel()
    {
        Load(gameObject.scene.name);
    }
    public void GoToTitle()
    {
        if (loading) return;
        returningToMenu = true;
        Load("TitleScreen");
    }
    void Load(string scene)
    {
        if (loading) return;
        loading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    void OnDestroy() { Time.timeScale = 1f; }

    public void ShowSound()
    {
        NewPage("SOUND", "Original chiptune music and retro sound effects.");
        Label(page.transform, "MUSIC", 85, 25, new Vector2(800,40), Color.white);
        VolumeSlider("Music Volume", 30, GameAudio.MusicVolume, value => GameAudio.SetMusicVolume(value));
        Label(page.transform, "SOUND EFFECTS", -55, 25, new Vector2(800,40), Color.white);
        VolumeSlider("Sound Effects Volume", -110, GameAudio.SfxVolume, value => GameAudio.SetSfxVolume(value));
        Label(page.transform, "Slide all the way left to mute. Your settings are saved.", -175, 20, new Vector2(1000,45), Color.white);
        Button(page.transform, "BACK", -245, health == null ? (UnityEngine.Events.UnityAction)ShowTitle : ShowPause);
    }

    void VolumeSlider(string name, float y, float value, UnityEngine.Events.UnityAction<float> changed)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Slider));
        go.transform.SetParent(page.transform, false);
        var rect = go.GetComponent<RectTransform>();rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f);rect.anchoredPosition = new Vector2(0,y);rect.sizeDelta = new Vector2(520,24);
        go.GetComponent<UnityEngine.UI.Image>().color = new Color(.15f,.22f,.3f);
        var fill = new GameObject("Fill",typeof(RectTransform),typeof(UnityEngine.UI.Image));fill.transform.SetParent(go.transform,false);
        var fillRect = fill.GetComponent<RectTransform>();fillRect.anchorMin = Vector2.zero;fillRect.anchorMax = Vector2.one;fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
        fill.GetComponent<UnityEngine.UI.Image>().color = new Color(.15f,.8f,.75f);fill.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var handle = new GameObject("Handle",typeof(RectTransform),typeof(UnityEngine.UI.Image));handle.transform.SetParent(go.transform,false);
        var handleRect = handle.GetComponent<RectTransform>();handleRect.sizeDelta = new Vector2(24,40);handle.GetComponent<UnityEngine.UI.Image>().color = Color.white;
        var slider = go.GetComponent<UnityEngine.UI.Slider>();slider.fillRect = fillRect;slider.handleRect = handleRect;slider.targetGraphic = handle.GetComponent<UnityEngine.UI.Image>();
        slider.minValue = 0;slider.maxValue = 1;slider.SetValueWithoutNotify(value);slider.onValueChanged.AddListener(changed);
    }

    public void ShowArenaPreparation(System.Action<bool> choose)
    {
        if (choosingArena || health == null || health.IsGameOver) return;
        choosingArena = true;
        Time.timeScale = 0f;
        if (progress != null) progress.Notify("", 0f);
        NewPage("BEFORE YOU ENTER", "Choose your preparation for the final chamber.");
        var safe = "RESTORE: FULL HEALTH / 3 LIVES";
        var risky = "SECRET LEVEL 3: HALF HEALTH / 1 LIFE";
        Button(page.transform, safe, 35, () => FinishArenaPreparation(false, choose));
        Button(page.transform, risky, -55, () => FinishArenaPreparation(true, choose));
        Label(page.transform, "Restore keeps your current class abilities.\nSecret Level 3 grants upgraded abilities and TRIPLE DAMAGE.\nYour choice lasts for this level. Restarting lets you choose again.",
            -180, 22, new Vector2(1100, 130), new Color(0.9f, 0.92f, 1f));
    }

    private void FinishArenaPreparation(bool secret, System.Action<bool> choose)
    {
        if (!choosingArena) return;
        choosingArena = false;
        if (page != null) { page.SetActive(false); Destroy(page); }
        choose(secret);
        Time.timeScale = 1f;
    }
}
