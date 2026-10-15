using UnityEngine;

public class ThemeManager : MonoBehaviour
{
  public static ThemeManager Instance { get; private set; }

  [SerializeField] private ColorPalette palette;

  public ColorPalette Palette => palette;

  private void Awake()
  {
    if (Instance != null)
    {
      Destroy(gameObject);
      return;
    }

    Instance = this;
  }

  public Color Get(ColorRole role)
  {
    if (palette == null)
    {
      Debug.LogWarning("[ThemeManager] No ColorPalette assigned.");
      return Color.white;
    }

    return palette.Get(role);
  }

  public Color Primary => Get(ColorRole.Primary);
  public Color Secondary => Get(ColorRole.Secondary);
  public Color ButtonText => Get(ColorRole.ButtonText);
  public Color RegularText => Get(ColorRole.RegularText);
  public Color HighlightedText => Get(ColorRole.HighlightedText);
  public Color DarkBackground => Get(ColorRole.DarkBackground);
  public Color LightBackground => Get(ColorRole.LightBackground);

  public static Color GetColor(ColorRole role)
  {
    return Instance != null ? Instance.Get(role) : Color.white;
  }
}
