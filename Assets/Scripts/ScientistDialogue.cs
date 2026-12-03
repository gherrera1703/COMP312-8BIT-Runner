using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ScientistDialogue : MonoBehaviour
{
    private readonly Queue<(string[] messages, Action complete, Action started)> queue = new();
    private (string[] messages, Action complete, Action started) active;
    private ScientistAnimationSet animationSet;
    private TMP_Text body;
    private Image portrait;
    private GameObject panel;
    private float wordsPerMinute;
    private float extraSeconds;
    private float minimumSeconds;
    private float elapsed;
    private float duration;
    private int index;

    public void Initialize(GameObject root, TMP_Text text, Image icon, ScientistAnimationSet animations,
        float wpm, float extra, float minimum)
    {
        panel = root;
        body = text;
        portrait = icon;
        animationSet = animations;
        wordsPerMinute = Mathf.Max(1f, wpm);
        extraSeconds = Mathf.Max(0f, extra);
        minimumSeconds = Mathf.Max(0.1f, minimum);
        panel.SetActive(false);
    }

    public void Enqueue(string[] messages, Action complete = null, Action started = null)
    {
        if (messages == null || messages.Length == 0) return;
        queue.Enqueue((messages, complete, started));
        if (active.messages == null) StartNext();
    }

    public void Cancel()
    {
        queue.Clear();
        active = default;
        panel.SetActive(false);
    }

    private void StartNext()
    {
        if (active.messages != null || queue.Count == 0) return;
        active = queue.Dequeue();
        index = 0;
        panel.SetActive(true);
        active.started?.Invoke();
        ShowMessage();
    }

    private void ShowMessage()
    {
        string message = active.messages[index];
        body.text = message;
        duration = ReadingSeconds(message, wordsPerMinute, extraSeconds, minimumSeconds);
        elapsed = 0f;
        portrait.sprite = animationSet.PortraitFrame(0f);
    }

    public static float ReadingSeconds(string message, float wpm, float extra, float minimum)
    {
        int words = Regex.Matches(Regex.Replace(message, "<[^>]+>", ""), @"\S+").Count;
        return Mathf.Max(minimum, words * 60f / Mathf.Max(1f, wpm) + extra);
    }

    void Update()
    {
        if (active.messages == null) return;
        elapsed += Time.deltaTime;
        portrait.sprite = animationSet.PortraitFrame(elapsed);
        if (elapsed < duration) return;
        if (++index < active.messages.Length)
        {
            ShowMessage();
            return;
        }

        Action complete = active.complete;
        active = default;
        panel.SetActive(false);
        complete?.Invoke();
        StartNext();
    }
}
