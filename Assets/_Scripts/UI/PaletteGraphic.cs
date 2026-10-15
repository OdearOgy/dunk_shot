using UnityEngine;
using UnityEngine.UI;

namespace DunkShot
{
  /// <summary>
  /// Colors a UI Graphic (Text, TMP_Text, Image) from the current theme by role.
  /// Add it once to a prefab (e.g. a Text prefab) and reuse that prefab everywhere.
  /// </summary>
  [RequireComponent(typeof(Graphic))]
  [ExecuteAlways]
  public class PaletteGraphic : MonoBehaviour
  {
    [SerializeField] private ColorRole role = ColorRole.RegularText;
    [SerializeField] private bool keepAlpha = true;

    private Graphic _graphic;
    private ThemeManager _manager;

    private void OnEnable()
    {
      Apply();
    }

    private void OnValidate()
    {
      Apply();
    }

    public void SetRole(ColorRole newRole)
    {
      role = newRole;
      Apply();
    }

    private void Apply()
    {
      if (_graphic == null)
        _graphic = GetComponent<Graphic>();

      if (_graphic == null)
        return;

      ColorPalette palette = ResolvePalette();
      if (palette == null)
        return;

      Color color = palette.Get(role);
      if (keepAlpha)
        color.a = _graphic.color.a;

      _graphic.color = color;
    }

    private ColorPalette ResolvePalette()
    {
      if (ThemeManager.Instance != null)
        return ThemeManager.Instance.Palette;

      if (_manager == null)
        _manager = FindFirstObjectByType<ThemeManager>();

      return _manager != null ? _manager.Palette : null;
    }
  }
}
