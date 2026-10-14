using UnityEngine;
using UnityEngine.UI;

namespace DunkShot
{
  public class HudController : MonoBehaviour
  {
    private Text _scoreText;
    private Text _gameOverTitle;
    private Text _gameOverScore;
    private Text _gameOverHint;
    private Font _font;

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

      _gameOverTitle = CreateText(
        canvasGo.transform, "GameOverTitle", 120,
        TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
        new Vector2(0f, 160f), new Vector2(1000f, 200f), new Color(1f, 0.35f, 0.25f, 1f));

      _gameOverScore = CreateText(
        canvasGo.transform, "GameOverScore", 80,
        TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
        new Vector2(0f, 20f), new Vector2(1000f, 140f), Color.white);

      _gameOverHint = CreateText(
        canvasGo.transform, "GameOverHint", 48,
        TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
        new Vector2(0f, -120f), new Vector2(1000f, 100f), new Color(1f, 1f, 1f, 0.8f));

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
      if (_scoreText != null)
        _scoreText.text = score.ToString();
    }

    public void ShowGameOver(int score)
    {
      if (_gameOverTitle != null)
        _gameOverTitle.text = "GAME OVER";

      if (_gameOverScore != null)
        _gameOverScore.text = "SCORE " + score;

      if (_gameOverHint != null)
        _gameOverHint.text = "Tap to play again";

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
