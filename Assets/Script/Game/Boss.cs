using UnityEngine;
using System.Collections;

// ボスの処理
// 必ずしもこの通りじゃなくてもいいです
public class Boss : Enemy
{
    private void Start()
    {
        StartCoroutine( AttackRoutine() );
    }

    IEnumerator AttackRoutine()
    {
        while( true )
        {
            ShootSpread();

            yield return new WaitForSeconds( 2f );
        }
    }

    void ShootSpread()
    {
        Debug.Log( "弾発射" );
    }
}