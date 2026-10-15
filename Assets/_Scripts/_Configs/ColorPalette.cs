using UnityEngine;

public enum ColorRole
{
  [InspectorName("primary")] Primary,
  [InspectorName("secondary")] Secondary,
  [InspectorName("btn text")] ButtonText,
  [InspectorName("regular text")] RegularText,
  [InspectorName("highlighted text")] HighlightedText,
  [InspectorName("dark mode bg")] DarkBackground,
  [InspectorName("light mode bg")] LightBackground
}

[CreateAssetMenu(fileName = "ColorPalette", menuName = "Dunk Shot/Color Palette")]
public class ColorPalette : ScriptableObject
{
  [Header("Brand")]
  public Color primary = new Color(1f, 0.5412f, 0f, 1f);          // #FF8A00
  public Color secondary = new Color(0.1176f, 0.6196f, 1f, 1f);   // #1E9EFF

  [Header("Text")]
  public Color btnText = Color.white;                              // #FFFFFF
  public Color regularText = new Color(0.7412f, 0.7412f, 0.7412f, 1f); // #BDBDBD
  public Color highlightedText = new Color(1f, 0.5412f, 0f, 1f);   // #FF8A00

  [Header("Background")]
  public Color darkModeBg = new Color(0.1294f, 0.1294f, 0.1294f, 1f);  // #212121
  public Color lightModeBg = new Color(0.8510f, 0.8510f, 0.8510f, 1f); // #D9D9D9

  public Color Get(ColorRole role)
  {
    switch (role)
    {
      case ColorRole.Primary: return primary;
      case ColorRole.Secondary: return secondary;
      case ColorRole.ButtonText: return btnText;
      case ColorRole.RegularText: return regularText;
      case ColorRole.HighlightedText: return highlightedText;
      case ColorRole.DarkBackground: return darkModeBg;
      case ColorRole.LightBackground: return lightModeBg;
      default: return Color.white;
    }
  }
}
