using UnityEngine;

public class GameEnum
{
    public enum GameState
    {
        Title,
        Play,
        GameOver,
        Clear
    }

    public enum ItemType
    {
        Speed,
        Shield,
        Weapon,
        ItemMax
    }

    public enum EnemyType
    {
        Bullet,
        EnemyBreakEffect,
        Zako1,
        Zako2,
        Zako3,
        Boss,
        EnemyMax
    }

    public enum PlayerID
    {
        Player1,
        Player2,
        PlayerMax
    }

    public enum MultiPlayMode
    {
        SinglePlayer,       // 完全単体実行（通信なし）
        LocalDualInstance,  // 1台のPCで2つのアプリを起動
        NetworkMultiPlayer, // 2台以上のPCで通信対戦
    }

}
