using System.Collections;
using UnityEngine;

namespace DunkShot
{
  public class HoopController : MonoBehaviour
  {
    [Header("Visuals")]
    [SerializeField] private Color currentRimColor = new Color(0.62f, 0.62f, 0.62f, 1f);
    [SerializeField] private Color targetRimColor = Color.white;
    [SerializeField] private Color grayedColor = new Color(0.4f, 0.4f, 0.4f, 1f);

    [Header("Layout")]
    [SerializeField] private float restHeight = 0.2f;
    [SerializeField] private float despawnDuration = 0.3f;
    [SerializeField] private float spawnPopDuration = 0.2f;

    private Collider2D _rimCollider;
    private Collider2D _netCollider;
    private SpriteRenderer _rimRenderer;
    private SpriteRenderer[] _renderers;
    private GameObject _scoreZone;
    private GameController _game;
    private Vector3 _restPosition;
    private Quaternion _restRotation;

    public int Index { get; private set; }
    public bool IsTarget { get; private set; }
    public bool Scored { get; set; }

    private void Awake()
    {
      if (transform.parent != null && transform.parent.GetComponentInParent<HoopController>() != null)
      {
        Destroy(this);
        return;
      }

      Cache();
    }

    private void Cache()
    {
      if (_rimRenderer == null)
      {
        Transform rim = transform.Find("rim");
        if (rim != null)
        {
          _rimCollider = rim.GetComponent<Collider2D>();
          _rimRenderer = rim.GetComponent<SpriteRenderer>();
        }
      }

      if (_netCollider == null)
      {
        Transform net = transform.Find("net");
        if (net != null)
        {
          _netCollider = net.GetComponent<Collider2D>();

          HoopTrigger stray = net.GetComponent<HoopTrigger>();
          if (stray != null)
            Destroy(stray);
        }
      }

      if (_renderers == null)
        _renderers = GetComponentsInChildren<SpriteRenderer>(true);

      EnsureScoreZone();
    }

    private void EnsureScoreZone()
    {
      if (_scoreZone != null)
        return;

      Transform zone = transform.Find("scoreZone");

      if (zone == null)
      {
        Debug.LogWarning($"[HoopController] No 'scoreZone' child found on {name}.");
        return;
      }

      GameObject go = zone.gameObject;

      if (go.GetComponent<HoopTrigger>() == null)
        go.AddComponent<HoopTrigger>();

      _scoreZone = go;
    }

    public void Configure(int index, bool isTarget, GameController game)
    {
      Index = index;
      IsTarget = isTarget;
      _game = game;
      Scored = false;
      Cache();
      ApplyVisual();

      _restPosition = transform.position;
      _restRotation = transform.rotation;
    }

    public void AimAt(float aimAngle, Vector2 pivot)
    {
      transform.position = _restPosition;
      transform.rotation = _restRotation;

      float delta = Mathf.DeltaAngle(transform.eulerAngles.z, aimAngle);
      transform.RotateAround(pivot, Vector3.forward, delta);
    }

    public void ResetAim()
    {
      transform.position = _restPosition;
      transform.rotation = _restRotation;
    }

    public void SetTarget(bool isTarget)
    {
      IsTarget = isTarget;
      ApplyVisual();
    }

    private void ApplyVisual()
    {
      Cache();
      if (_rimRenderer != null)
        _rimRenderer.color = IsTarget ? targetRimColor : currentRimColor;
    }

    public Vector2 MouthWorld
    {
      get
      {
        if (_rimCollider == null)
          return transform.position;

        Bounds b = _rimCollider.bounds;
        return new Vector2(b.center.x, b.max.y);
      }
    }

    public float MouthHalfWidth
    {
      get { return _rimCollider != null ? _rimCollider.bounds.extents.x : 0.5f; }
    }

    public Vector2 RestPoint
    {
      get
      {
        float top = _netCollider != null ? _netCollider.bounds.max.y : MouthWorld.y;
        return new Vector2(MouthWorld.x, top - restHeight);
      }
    }

    public void PlaySpawnPop()
    {
      SoundManager.Instance?.PlayBasketSpawn();
      StartCoroutine(SpawnPopRoutine());
    }

    private IEnumerator SpawnPopRoutine()
    {
      Vector3 target = transform.localScale;
      float timer = 0f;

      while (timer < spawnPopDuration)
      {
        timer += Time.deltaTime;
        float k = Mathf.Clamp01(timer / spawnPopDuration);
        transform.localScale = Vector3.Lerp(target * 0.2f, target, k);
        yield return null;
      }

      transform.localScale = target;
    }

    public void GrayOut()
    {
      Cache();
      if (_renderers == null)
        return;

      for (int i = 0; i < _renderers.Length; i++)
      {
        if (_renderers[i] == null)
          continue;

        Color c = _renderers[i].color;
        _renderers[i].color = new Color(grayedColor.r, grayedColor.g, grayedColor.b, c.a);
      }
    }

    public void Despawn()
    {
      StartCoroutine(DespawnRoutine());
    }

    private IEnumerator DespawnRoutine()
    {
      Vector3 start = transform.localScale;
      float timer = 0f;

      while (timer < despawnDuration)
      {
        timer += Time.deltaTime;
        float k = Mathf.Clamp01(timer / despawnDuration);
        transform.localScale = Vector3.Lerp(start, start * 0.3f, k);
        yield return null;
      }

      Destroy(gameObject);
    }

    public void HandleBallEntered(Collider2D other)
    {
      if (!IsTarget || Scored)
        return;

      if (GameManager.Instance == null || GameManager.Instance.State != GameState.Shooting)
        return;

      Rigidbody2D rb = other.attachedRigidbody;
      if (rb == null)
        return;

      if (rb.linearVelocity.y > -0.1f)
        return;

      float dx = Mathf.Abs(rb.position.x - MouthWorld.x);
      if (dx > MouthHalfWidth + 0.15f)
        return;

      Scored = true;
      _game?.OnBallScored(this);
    }
  }

  public class HoopTrigger : MonoBehaviour
  {
    private HoopController _hoop;

    private void Awake()
    {
      _hoop = GetComponentInParent<HoopController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
      if (!other.CompareTag("BALL"))
        return;

      if (_hoop == null)
        _hoop = GetComponentInParent<HoopController>();

      if (_hoop != null)
        _hoop.HandleBallEntered(other);
    }
  }
}
