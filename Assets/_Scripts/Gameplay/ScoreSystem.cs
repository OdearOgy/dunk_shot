using UnityEngine;

namespace DunkShot
{
  public enum ScoreKind
  {
    Normal,
    Bounce,
    Perfect
  }

  public struct ScoreResult
  {
    public ScoreKind Kind;
    public int Points;
    public int Total;
    public int BounceCount;
    public int PerfectStreak;
  }

  public class ScoreSystem
  {
    public const string BestScoreKey = "DunkShot.BestScore";
    public const int PerfectBonusCap = 10;

    public int Score { get; private set; }
    public int Best { get; private set; }
    public int PerfectStreak { get; private set; }
    public bool NewBest { get; private set; }

    public ScoreSystem()
    {
      Best = PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    public void ResetRun()
    {
      Score = 0;
      PerfectStreak = 0;
      NewBest = false;
    }

    public ScoreResult RegisterMake(bool touchedRim, int bounceCount)
    {
      ScoreKind kind;
      int points;

      if (bounceCount > 0)
      {
        kind = ScoreKind.Bounce;
        points = 1;
        PerfectStreak = 0;
      }
      else if (touchedRim)
      {
        kind = ScoreKind.Normal;
        points = 1;
        PerfectStreak = 0;
      }
      else
      {
        kind = ScoreKind.Perfect;
        PerfectStreak++;
        points = Mathf.Min(PerfectStreak + 1, PerfectBonusCap);
      }

      Score += points;

      if (Score > Best)
      {
        Best = Score;
        NewBest = true;
        PlayerPrefs.SetInt(BestScoreKey, Best);
        PlayerPrefs.Save();
      }

      return new ScoreResult
      {
        Kind = kind,
        Points = points,
        Total = Score,
        BounceCount = bounceCount,
        PerfectStreak = PerfectStreak
      };
    }

    public void RegisterMiss()
    {
      PerfectStreak = 0;
    }
  }
}
