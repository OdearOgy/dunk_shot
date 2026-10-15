using UnityEngine;

public class SoundManager : MonoBehaviour
{
  public static SoundManager Instance { get; private set; }

  [SerializeField] private SoundLibrary library;
  [SerializeField] private int sfxPoolSize = 6;

  private AudioSource[] sfxSources;
  private int sfxIndex = 0;

  private void Awake()
  {
    if (Instance != null)
    {
      Destroy(gameObject);
      return;
    }

    Instance = this;

    sfxSources = new AudioSource[sfxPoolSize];
    for (int i = 0; i < sfxPoolSize; i++)
    {
      AudioSource src = gameObject.AddComponent<AudioSource>();
      src.playOnAwake = false;
      sfxSources[i] = src;
    }
  }

  public void PlaySFX(AudioClip clip, float volume = 1f)
  {
    if (clip == null || sfxSources == null || sfxSources.Length == 0) return;

    AudioSource src = sfxSources[sfxIndex];
    sfxIndex = (sfxIndex + 1) % sfxSources.Length;

    src.PlayOneShot(clip, volume);
  }

  public void PlayButtonClick() => PlaySFX(library?.buttonClick);
  public void PlayRimHit() => PlaySFX(library?.rimHit);
  public void PlayScoreSwish() => PlaySFX(library?.scoreSwish);
  public void PlayNetBrush() => PlaySFX(Pick(library?.netBrush0, library?.netBrush1, library?.netBrush2));
  public void PlayBouncerHit() => PlaySFX(Pick(library?.bouncerHit1, library?.bouncerHit2, library?.bouncerHit3, library?.bouncerHit4, library?.bouncerHit5));
  public void PlayWallObstacle() => PlaySFX(library?.wallObstacle);

  public void PlayRelease(float power01)
  {
    AudioClip clip = power01 < 0.34f ? library?.releaseLow
                   : power01 < 0.67f ? library?.releaseMid
                   : library?.releaseHigh;
    PlaySFX(clip);
  }

  public void PlayScoreSimple() => PlaySFX(library?.scoreSimple);
  public void PlayScoreBounce() => PlaySFX(library?.scoreBounce);

  public void PlayPerfectStreak(int streak)
  {
    AudioClip clip;

    switch (Mathf.Clamp(streak, 1, 10))
    {
      case 1: clip = library?.scorePerfect1; break;
      case 2: clip = library?.scorePerfect2; break;
      case 3: clip = library?.scorePerfect3; break;
      case 4: clip = library?.scorePerfect4; break;
      case 5: clip = library?.scorePerfect5; break;
      case 6: clip = library?.scorePerfect6; break;
      case 7: clip = library?.scorePerfect7; break;
      case 8: clip = library?.scorePerfect8; break;
      case 9: clip = library?.scorePerfect9; break;
      default: clip = library?.scorePerfect10; break;
    }

    PlaySFX(clip);
  }

  public void PlayStarMultiplier(int multiplier)
  {
    AudioClip clip = multiplier <= 2 ? library?.starMultiplier2
                   : multiplier == 3 ? library?.starMultiplier3
                   : library?.starMultiplier4;
    PlaySFX(clip);
  }

  public void PlayBasketSpawn() => PlaySFX(library?.basketSpawn);
  public void PlayBurnStart() => PlaySFX(library?.burnStart);
  public void PlayBurnOnBasketTouch() => PlaySFX(library?.burnOnBasketTouch);

  public void PlayFireballRelease(int tier)
  {
    AudioClip clip = tier <= 1 ? library?.fireballRelease1
                   : tier == 2 ? library?.fireballRelease2
                   : library?.fireballRelease3;
    PlaySFX(clip);
  }

  public void PlayConfettiBurst() => PlaySFX(Pick(library?.confettiBurst1, library?.confettiBurst2));
  public void PlayLogo() => PlaySFX(library?.logo);
  public void PlayGameOver() => PlaySFX(library?.gameOver);
  public void PlayCoin() => PlaySFX(library?.coin);

  private static AudioClip Pick(params AudioClip[] clips)
  {
    int start = Random.Range(0, clips.Length);

    for (int i = 0; i < clips.Length; i++)
    {
      AudioClip clip = clips[(start + i) % clips.Length];
      if (clip != null)
        return clip;
    }

    return null;
  }
}
