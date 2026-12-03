using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameAudio : MonoBehaviour
{
    private static GameAudio instance;
    private GameAudioBank bank;
    private AudioSource music;
    private readonly AudioSource[] voices = new AudioSource[8];
    private readonly float[] voiceGains = new float[8];
    private readonly float[] lastPlayed = new float[15];
    private int nextVoice;
    private float transition = 1f;
    private Coroutine changingMusic;
    public static float MusicVolume { get; private set; } = 0.35f;
    public static float SfxVolume { get; private set; } = 0.7f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSession() { instance = null; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap() { Ensure(); }
    static void Ensure()
    {
        if (instance == null) new GameObject("Game Audio").AddComponent<GameAudio>();
    }
    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this; DontDestroyOnLoad(gameObject);
        bank = Resources.Load<GameAudioBank>("GameAudioBank");
        MusicVolume = PlayerPrefs.GetFloat("8BitRunner.Audio.Music", 0.35f);
        SfxVolume = PlayerPrefs.GetFloat("8BitRunner.Audio.SFX", 0.7f);
        music = gameObject.AddComponent<AudioSource>();music.playOnAwake = false;music.loop = true;music.spatialBlend = 0f;music.volume = 0f;
        for (int i = 0; i < voices.Length; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();voices[i].playOnAwake = false;voices[i].spatialBlend = 0f;
            lastPlayed[i] = -100f;
        }
        for (int i = 8; i < lastPlayed.Length; i++) lastPlayed[i] = -100f;
        SceneManager.sceneLoaded += SceneLoaded;
        SceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }
    void OnDestroy() { SceneManager.sceneLoaded -= SceneLoaded; if (instance == this) instance = null; }
    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        int track = scene.name == "MainLevel" ? 1 : scene.name == "Level2" ? 2 : scene.name == "Level3" ? 3 : (scene.name == "SecretLevel" || scene.name == "VaultLevel" || scene.name == "BossLevel") ? 4 : 0;
        if (bank != null && bank.music != null && track < bank.music.Length && music.clip != bank.music[track])
        {
            if (changingMusic != null) StopCoroutine(changingMusic);
            changingMusic = StartCoroutine(ChangeMusic(bank.music[track]));
        }
        if (scene.name == "MainLevel")
        {
            var player = Object.FindAnyObjectByType<PlayerHealth>();
            if (player != null && player.GetComponent<FirstLevelTutorial>() == null) player.gameObject.AddComponent<FirstLevelTutorial>();
        }
    }
    IEnumerator ChangeMusic(AudioClip clip)
    {
        if (music.isPlaying)
            for (float t = 0; t < 0.18f; t += Time.unscaledDeltaTime) { transition = 1f - t / 0.18f; yield return null; }
        music.clip = clip;music.Play();
        for (float t = 0; t < 0.25f; t += Time.unscaledDeltaTime) { transition = t / 0.25f; yield return null; }
        transition = 1f;
    }
    void Update()
    {
        music.volume = MusicVolume * transition * (Time.timeScale == 0f ? 0.55f : 1f);
        for (int i = 0; i < voices.Length; i++) voices[i].volume = SfxVolume * voiceGains[i];
    }
    public static void Play(GameSound sound)
    {
        if (!Application.isPlaying) return;
        Ensure();int index = (int)sound;
        if (instance.bank == null || index >= instance.bank.effects.Length || instance.bank.effects[index] == null) return;
        if (Time.unscaledTime - instance.lastPlayed[index] < (sound == GameSound.Impact ? 0.045f : 0.025f)) return;
        instance.lastPlayed[index] = Time.unscaledTime;
        int voice = instance.nextVoice++ % instance.voices.Length;
        var source = instance.voices[voice];source.Stop();source.clip = instance.bank.effects[index];
        float gain = sound == GameSound.EnemyShoot ? 0.45f : sound == GameSound.Impact || sound == GameSound.Land ? 0.55f : 0.85f;
        instance.voiceGains[voice] = gain;source.volume = SfxVolume * gain;
        source.pitch = sound == GameSound.Coin ? Random.Range(0.96f, 1.06f) : 1f;source.Play();
    }
    public static void SetMusicVolume(float value, bool save = true)
    {
        MusicVolume = Mathf.Clamp01(value);
        if (save) { PlayerPrefs.SetFloat("8BitRunner.Audio.Music", MusicVolume);PlayerPrefs.Save(); }
    }
    public static void SetSfxVolume(float value, bool save = true)
    {
        SfxVolume = Mathf.Clamp01(value);
        if (save) { PlayerPrefs.SetFloat("8BitRunner.Audio.SFX", SfxVolume);PlayerPrefs.Save(); }
    }
}
