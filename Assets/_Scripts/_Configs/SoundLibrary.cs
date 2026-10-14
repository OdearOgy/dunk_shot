using UnityEngine;

[CreateAssetMenu(fileName = "SoundLibrary", menuName = "Dunk Shot/Sound Library")]
public class SoundLibrary : ScriptableObject
{
  [Header("UI button tap")]
  public AudioClip buttonClick;

  [Header("Base ball hits the rim / backboard / wall edge")]
  public AudioClip rimHit;

  [Header("Base ball swishes through the net (make)")]
  public AudioClip scoreSwish;

  [Header("Ball brushes the net (variant 0)")]
  public AudioClip netBrush0;

  [Header("Ball brushes the net (variant 1)")]
  public AudioClip netBrush1;

  [Header("Ball brushes the net (variant 2)")]
  public AudioClip netBrush2;

  [Header("Circular bouncer impact (variant 1)")]
  public AudioClip bouncerHit1;

  [Header("Circular bouncer impact (variant 2)")]
  public AudioClip bouncerHit2;

  [Header("Circular bouncer impact (variant 3)")]
  public AudioClip bouncerHit3;

  [Header("Circular bouncer impact (variant 4)")]
  public AudioClip bouncerHit4;

  [Header("Circular bouncer impact (variant 5)")]
  public AudioClip bouncerHit5;

  [Header("Wall obstacle bounce")]
  public AudioClip wallObstacle;

  [Header("Shoot whoosh (low power)")]
  public AudioClip releaseLow;

  [Header("Shoot whoosh (medium power)")]
  public AudioClip releaseMid;

  [Header("Shoot whoosh (high power)")]
  public AudioClip releaseHigh;

  [Header("Normal make (touched the rim)")]
  public AudioClip scoreSimple;

  [Header("Make after a bounce")]
  public AudioClip scoreBounce;

  [Header("Perfect streak make (level 1)")]
  public AudioClip scorePerfect1;

  [Header("Perfect streak make (level 2)")]
  public AudioClip scorePerfect2;

  [Header("Perfect streak make (level 3)")]
  public AudioClip scorePerfect3;

  [Header("Perfect streak make (level 4)")]
  public AudioClip scorePerfect4;

  [Header("Perfect streak make (level 5)")]
  public AudioClip scorePerfect5;

  [Header("Perfect streak make (level 6)")]
  public AudioClip scorePerfect6;

  [Header("Perfect streak make (level 7)")]
  public AudioClip scorePerfect7;

  [Header("Perfect streak make (level 8)")]
  public AudioClip scorePerfect8;

  [Header("Perfect streak make (level 9)")]
  public AudioClip scorePerfect9;

  [Header("Perfect streak make (level 10)")]
  public AudioClip scorePerfect10;

  [Header("Star multiplier reward x2")]
  public AudioClip starMultiplier2;

  [Header("Star multiplier reward x3")]
  public AudioClip starMultiplier3;

  [Header("Star multiplier reward x4")]
  public AudioClip starMultiplier4;

  [Header("New hoop spawn")]
  public AudioClip basketSpawn;

  [Header("Fire streak ignites")]
  public AudioClip burnStart;

  [Header("Flaming ball touches the basket")]
  public AudioClip burnOnBasketTouch;

  [Header("Flaming ball launch (tier 1)")]
  public AudioClip fireballRelease1;

  [Header("Flaming ball launch (tier 2)")]
  public AudioClip fireballRelease2;

  [Header("Flaming ball launch (tier 3)")]
  public AudioClip fireballRelease3;

  [Header("Best-score confetti burst (variant 1)")]
  public AudioClip confettiBurst1;

  [Header("Best-score confetti burst (variant 2)")]
  public AudioClip confettiBurst2;

  [Header("Main menu logo reveal")]
  public AudioClip logo;

  [Header("Game over sting")]
  public AudioClip gameOver;

  [Header("Star collected")]
  public AudioClip coin;
}
