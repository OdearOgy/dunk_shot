using UnityEngine;

namespace DunkShot
{
  public enum GameState
  {
    IntroDrop,
    Aiming,
    Shooting,
    Scoring,
    GameOver
  }

  public class GameManager : MonoBehaviour
  {
    public static GameManager Instance { get; private set; }
    public GameState State { get; private set; }

    private void Awake()
    {
      if (Instance != null)
      {
        Destroy(gameObject);
        return;
      }

      Instance = this;
      DontDestroyOnLoad(gameObject);
    }

    public void SetState(GameState newState)
    {
      State = newState;
      Debug.Log($"[GameManager] State: {newState}");
    }
  }
}
