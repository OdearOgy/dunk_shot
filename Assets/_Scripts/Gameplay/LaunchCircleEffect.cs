using UnityEngine;

namespace DunkShot
{
  public class LaunchCircleEffect : MonoBehaviour
  {
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float maxScale = 2.5f;

    private float _timer;
    private Color _startColor;
    private Vector3 _startScale;

    private void Start()
    {
      _startColor = sr.color;
      _startScale = transform.localScale;
    }

    private void Update()
    {
      _timer += Time.deltaTime;
      float t = _timer / duration;

      transform.localScale = Vector3.Lerp(_startScale, _startScale * maxScale, t);

      Color c = _startColor;
      c.a = Mathf.Lerp(1f, 0f, t);
      sr.color = c;

      if (_timer >= duration)
      {
        Destroy(gameObject);
      }
    }
  }
}
