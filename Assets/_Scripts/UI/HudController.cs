using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DunkShot
{
  public class HudController : MonoBehaviour
  {
    private Text _scoreText;
    private Text _bestText;
    private Text _streakText;
    private Text _feedbackText;
    private Text _gameOverTitle;
    private Text _gameOverScore;
    private Text _gameOverHint;
    private Font _font;

    private Coroutine _feedbackRoutine;
    private Coroutine _scorePopRoutine;
    private int _lastScore;

    private void Awake()
    {
      Build();
    }

    private void Build()
    {
      if (_scoreText != null)
        return;

      GameObject canvasGo = new GameObject("HUD");
      canvasGo.transform.SetParent(transform, false);

      Canvas canvas = canvasGo.AddComponent<Canvas>();
      canvas.renderMode = RenderMode.ScreenSpaceOverlay;
      canvas.sortingOrder = 100;

      CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
      scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
      scaler.referenceResolution = new Vector2(1080f, 1920f);
      scaler.matchWidthOrHeight = 0.5f;

      canvasGo.AddComponent<GraphicRaycaster>();

      _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

      _scoreText = CreateText(
        canvasGo.transform, "Score", 96,
        TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
        new Vector2(0f, -210f), new Vector2(900f, 160f), Color.white);

      _bestText = CreateText(
        canvasGo.transform, "Best", 42,
        TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
        new Vector2(0f, -350f), new Vector2(900f, 70f), new Color(1f, 1f, 1f, 0.75f));

      _streakText = CreateText(
        canvasGo.transform, "Streak", 40,
        TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
        new Vector2(320f, -250f), new Vector2(520f, 70f), new Color(1f, 0.85f, 0.3f, 1f));

      _feedbackText = CreateText(
        canvasGo.transform, "Feedback", 110,
        TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
        new Vector2(0f, 60f), new Vector2(900f, 190f), Color.white);

      _gameOverTitle = CreateText(
        canvasGo.transform, "GameOverTitle", 120,
        TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
        new Vector2(0f, 200f), new Vector2(1000f, 200f), new Color(1f, 0.35f, 0.25f, 1f));

      _gameOverScore = CreateText(
        canvasGo.transform, "GameOverScore", 80,
        TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
        new Vector2(0f, 40f), new Vector2(1000f, 140f), Color.white);

      _gameOverHint = CreateText(
        canvasGo.transform, "GameOverHint", 48,
        TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
        new Vector2(0f, -120f), new Vector2(1000f, 160f), new Color(1f, 1f, 1f, 0.8f));

      _feedbackText.enabled = false;
      _streakText.enabled = false;
      HideGameOver();
    }

    private Text CreateText(
      Transform parent,
      string name,
      int fontSize,
      TextAnchor anchor,
      Vector2 anchorMin,
      Vector2 anchorMax,
      Vector2 anchoredPos,
      Vector2 sizeDelta,
      Color color)
    {
      GameObject go = new GameObject(name);
      go.transform.SetParent(parent, false);

      Text text = go.AddComponent<Text>();
      text.font = _font;
      text.fontSize = fontSize;
      text.alignment = anchor;
      text.color = color;
      text.text = string.Empty;
      text.horizontalOverflow = HorizontalWrapMode.Overflow;
      text.verticalOverflow = VerticalWrapMode.Overflow;

      RectTransform rt = text.rectTransform;
      rt.anchorMin = anchorMin;
      rt.anchorMax = anchorMax;
      rt.pivot = new Vector2(0.5f, 0.5f);
      rt.anchoredPosition = anchoredPos;
      rt.sizeDelta = sizeDelta;

      return text;
    }

    public void SetScore(int score)
    {
      if (_scoreText == null)
        return;

      _scoreText.text = score.ToString();

      if (score > _lastScore)
      {
        if (_scorePopRoutine != null)
          StopCoroutine(_scorePopRoutine);
        _scorePopRoutine = StartCoroutine(PopRoutine(_scoreText.rectTransform));
      }

      _lastScore = score;
    }

    public void SetBest(int best)
    {
      if (_bestText != null)
        _bestText.text = "BEST: " + best;
    }

    public void SetStreak(int streak)
    {
      if (_streakText == null)
        return;

      if (streak >= 2)
      {
        _streakText.text = "Perfect x" + streak;
        _streakText.enabled = true;
      }
      else
      {
        _streakText.text = string.Empty;
        _streakText.enabled = false;
      }
    }

    public void ShowFeedback(string message, Color color)
    {
      if (_feedbackText == null)
        return;

      if (_feedbackRoutine != null)
        StopCoroutine(_feedbackRoutine);

      _feedbackRoutine = StartCoroutine(FeedbackRoutine(message, color));
    }

    private IEnumerator FeedbackRoutine(string message, Color color)
    {
      const float popDuration = 0.12f;
      const float holdDuration = 0.35f;
      const float fadeDuration = 0.45f;

      RectTransform rt = _feedbackText.rectTransform;
      _feedbackText.text = message;
      _feedbackText.color = color;
      _feedbackText.enabled = true;

      float t = 0f;
      while (t < popDuration)
      {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / popDuration);
        rt.localScale = Vector3.Lerp(Vector3.one * 0.6f, Vector3.one, k);
        yield return null;
      }
      rt.localScale = Vector3.one;

      t = 0f;
      while (t < holdDuration)
      {
        t += Time.deltaTime;
        yield return null;
      }

      t = 0f;
      while (t < fadeDuration)
      {
        t += Time.deltaTime;
        float k = 1f - Mathf.Clamp01(t / fadeDuration);
        Color c = color;
        c.a = k;
        _feedbackText.color = c;
        rt.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.15f, 1f - k);
        yield return null;
      }

      _feedbackText.enabled = false;
      rt.localScale = Vector3.one;
      _feedbackRoutine = null;
    }

    private IEnumerator PopRoutine(RectTransform rt)
    {
      const float duration = 0.18f;
      float t = 0f;

      while (t < duration)
      {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / duration);
        float scale = 1f + Mathf.Sin(k * Mathf.PI) * 0.25f;
        rt.localScale = Vector3.one * scale;
        yield return null;
      }

      rt.localScale = Vector3.one;
      _scorePopRoutine = null;
    }

    public void ShowGameOver(int score, int best)
    {
      if (_gameOverTitle != null)
        _gameOverTitle.text = "GAME OVER";

      if (_gameOverScore != null)
        _gameOverScore.text = "SCORE " + score;

      if (_gameOverHint != null)
        _gameOverHint.text = "BEST: " + best + "\nTap to play again";

      SetGameOverVisible(true);
    }

    public void HideGameOver()
    {
      SetGameOverVisible(false);
    }

    private void SetGameOverVisible(bool visible)
    {
      if (_gameOverTitle != null)
        _gameOverTitle.enabled = visible;

      if (_gameOverScore != null)
        _gameOverScore.enabled = visible;

      if (_gameOverHint != null)
        _gameOverHint.enabled = visible;
    }
  }
}
