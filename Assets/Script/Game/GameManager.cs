using UnityEngine;
using static GameEnum;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameState State;

    public int score;
    public int stage;

    void Awake()
    {
        Instance = this;
    }
}