using UnityEngine;

namespace DunkShot
{
  public struct ScoreResult
  {
    public bool Perfect;
    public int Points;
    public int Total;
    public int BounceCount;
    public int PerfectStreak;
    public bool NewBest;
  }

  public class ScoreSystem
  {
    public const string BestScoreKey = "DunkShot.BestScore";

    public int Score { get; private set; }
    public int Best { get; private set; }
    public int PerfectStreak { get; private set; }

    public void Load()
    {
      Best = PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    public void ResetRun()
    {
      Score = 0;
      PerfectStreak = 0;
    }

    public ScoreResult RegisterMake(bool touchedRim, int bounceCount)
    {
      bool perfect = !touchedRim;

      if (perfect)
        PerfectStreak++;
      else
        PerfectStreak = 0;

      int points = 1 + PerfectStreak + bounceCount;
      Score += points;

      bool newBest = false;
      if (Score > Best)
      {
        Best = Score;
        newBest = true;
        PlayerPrefs.SetInt(BestScoreKey, Best);
        PlayerPrefs.Save();
      }

      return new ScoreResult
      {
        Perfect = perfect,
        Points = points,
        Total = Score,
        BounceCount = bounceCount,
        PerfectStreak = PerfectStreak,
        NewBest = newBest
      };
    }

    public void RegisterMiss()
    {
      PerfectStreak = 0;
    }
  }
}
