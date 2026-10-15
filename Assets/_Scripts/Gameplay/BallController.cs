using System.Collections.Generic;
using UnityEngine;

namespace DunkShot
{
  public class BallController : MonoBehaviour
  {
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Sprite trajectoryDot;
    [SerializeField] private int trajectoryDotCount = 10;
    [SerializeField] private float dotSize = 0.11f;
    [SerializeField] private Color dotColor = Color.white;
    [SerializeField] private int dotSortingOrder = 0;
    [Tooltip("How many times the ball may bounce on a net before it stops bouncing.")]
    [SerializeField] private int maxNetBounces = 3;

    private readonly List<SpriteRenderer> _dots = new List<SpriteRenderer>();
    private Transform _dotRoot;
    private Sprite _runtimeDot;
    private int _rimLayer;
    private HoopController _ignoredHoop;
    private int _netBounceCount;

    public Rigidbody2D Rb => rb;
    public bool TouchedRim { get; private set; }
    public int BounceCount { get; private set; }

    private void Awake()
    {
      _dotRoot = new GameObject("TrajectoryDots").transform;
      _rimLayer = LayerMask.NameToLayer("Obstacles");
    }

    public void ResetContacts()
    {
      TouchedRim = false;
      BounceCount = 0;
      _netBounceCount = 0;
    }

    public void IgnoreHoop(HoopController hoop)
    {
      _ignoredHoop = hoop;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
      GameObject other = collision.collider.gameObject;
      HoopController hoop = collision.collider.GetComponentInParent<HoopController>();
      bool ignored = hoop != null && hoop == _ignoredHoop;
      Debug.Log($"[Ball] hit {other.name} tag={other.tag} layer={other.layer} hoop={(hoop != null)} ignored={ignored}");

      bool isRim = other.layer == _rimLayer;
      bool isNet = other.name == "net";
      bool isBoundary = other.CompareTag("BOUNDARIES_FLOOR")
                     || other.CompareTag("BOUNDARIES_LEFT")
                     || other.CompareTag("BOUNDARIES_RIGHT");

      // Impact sounds fire regardless of state/ignore, so bounces inside the
      // current hoop (intro drop, rattle-in) and through the net are audible.
      if (isRim)
        SoundManager.Instance?.PlayRimHit();
      else if (isNet)
      {
        SoundManager.Instance?.PlayNetBrush();

        _netBounceCount++;
        if (_netBounceCount > maxNetBounces)
        {
          rb.linearVelocity = Vector2.zero;
          rb.angularVelocity = 0f;
        }
      }

      if (GameManager.Instance == null || GameManager.Instance.State != GameState.Shooting)
        return;

      if (isBoundary)
      {
        BounceCount++;
        SoundManager.Instance?.PlayWallObstacle();
        return;
      }

      if (ignored)
        return;

      if (isRim)
        TouchedRim = true;
    }

    private void OnDestroy()
    {
      if (_dotRoot != null)
        Destroy(_dotRoot.gameObject);

      if (_runtimeDot != null)
      {
        Destroy(_runtimeDot.texture);
        Destroy(_runtimeDot);
      }
    }

    public void SetKinematic(bool on)
    {
      rb.bodyType = on ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
    }

    public void Stop()
    {
      rb.linearVelocity = Vector2.zero;
      rb.angularVelocity = 0f;
    }

    public void Launch(Vector2 velocity)
    {
      rb.linearVelocity = velocity;
    }

    public void MoveTo(Vector2 pos)
    {
      _netBounceCount = 0;
      rb.interpolation = RigidbodyInterpolation2D.None;
      rb.position = pos;
      transform.position = pos;
      Physics2D.SyncTransforms();
    }

    public bool IsSettled()
    {
      return rb.linearVelocity.magnitude < 0.15f
          && Mathf.Abs(rb.angularVelocity) < 0.15f;
    }

    public int TrajectoryDotCount
    {
      get { return trajectoryDotCount; }
    }

    public void ShowTrajectory(Vector3[] points, int count, float spacing)
    {
      if (count <= 0 || trajectoryDotCount <= 0)
      {
        HideTrajectory();
        return;
      }

      int used = 0;
      float gap = Mathf.Max(0.01f, spacing);

      for (int i = 0; i < trajectoryDotCount; i++)
        PlaceDot(ref used, SamplePath(points, count, i * gap));

      for (int i = used; i < _dots.Count; i++)
        _dots[i].enabled = false;
    }

    private Vector2 SamplePath(Vector3[] points, int count, float distance)
    {
      float travelled = 0f;

      for (int i = 1; i < count; i++)
      {
        Vector2 a = points[i - 1];
        Vector2 b = points[i];
        float segLen = Vector2.Distance(a, b);
        if (segLen <= 0.0001f)
          continue;

        if (travelled + segLen >= distance)
          return a + (b - a) / segLen * (distance - travelled);

        travelled += segLen;
      }

      return points[count - 1];
    }

    public void HideTrajectory()
    {
      for (int i = 0; i < _dots.Count; i++)
        _dots[i].enabled = false;
    }

    private void PlaceDot(ref int used, Vector2 pos)
    {
      SpriteRenderer dot;
      if (used < _dots.Count)
      {
        dot = _dots[used];
      }
      else
      {
        GameObject go = new GameObject("TrajectoryDot");
        go.transform.SetParent(_dotRoot, false);
        dot = go.AddComponent<SpriteRenderer>();
        dot.sprite = GetDotSprite();
        dot.color = dotColor;
        dot.sortingOrder = dotSortingOrder;
        _dots.Add(dot);
      }

      dot.transform.position = pos;
      dot.transform.localScale = Vector3.one * dotSize;
      dot.enabled = true;
      used++;
    }

    private Sprite GetDotSprite()
    {
      if (trajectoryDot != null)
        return trajectoryDot;

      if (_runtimeDot != null)
        return _runtimeDot;

      const int size = 32;
      Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
      {
        filterMode = FilterMode.Bilinear
      };

      float radius = size * 0.5f;
      for (int y = 0; y < size; y++)
      {
        for (int x = 0; x < size; x++)
        {
          float dx = x + 0.5f - radius;
          float dy = y + 0.5f - radius;
          float dist = Mathf.Sqrt(dx * dx + dy * dy);
          float alpha = Mathf.Clamp01(radius - dist);
          tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
        }
      }
      tex.Apply();

      _runtimeDot = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
      return _runtimeDot;
    }

    private void FixedUpdate()
    {
      if (rb.linearVelocity.magnitude > 0.1f)
        rb.angularVelocity = -rb.linearVelocity.magnitude * 10f;
    }
  }
}
