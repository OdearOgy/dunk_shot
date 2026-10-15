using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace DunkShot
{
  public class AnimatedButton : Button
  {
    [Header("Press animation")]
    [SerializeField] private float pressedScale = 0.9f;
    [SerializeField] private float animDuration = 0.1f;

    [Header("Audio")]
    [SerializeField] private bool playTapSound = true;

    private Vector3 _originalScale;
    private Coroutine _currentAnimation;

    protected override void Awake()
    {
      base.Awake();
      _originalScale = transform.localScale;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
      base.OnPointerDown(eventData);
      AnimateTo(_originalScale * pressedScale);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
      base.OnPointerUp(eventData);
      AnimateTo(_originalScale);
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
      base.OnPointerClick(eventData);

      if (playTapSound && IsInteractable() && SoundManager.Instance != null)
        SoundManager.Instance.PlayButtonClick();
    }

    private void AnimateTo(Vector3 target)
    {
      if (_currentAnimation != null)
        StopCoroutine(_currentAnimation);

      _currentAnimation = StartCoroutine(ScaleAnim(target));
    }

    private IEnumerator ScaleAnim(Vector3 target)
    {
      Vector3 start = transform.localScale;
      float elapsed = 0f;

      while (elapsed < animDuration)
      {
        transform.localScale = Vector3.Lerp(start, target, elapsed / animDuration);
        elapsed += Time.deltaTime;
        yield return null;
      }

      transform.localScale = target;
      _currentAnimation = null;
    }
  }
}
