using System.Collections.Generic;
using UnityEngine;
using static GameEnum;

public class EnemyManager : MonoBehaviour
{
    public EnemyPool bossPool;
    public EnemyPool zako1Pool;
    public EnemyPool zako2Pool;
    public EnemyPool zako3Pool;
    public EnemyPool bulletPool;
    public EnemyPool breakEffect;

    public void InitializePools( Transform parent )
    {
        bossPool.Initialize( parent , this );
        zako1Pool.Initialize( parent , this );
        zako2Pool.Initialize( parent , this );
        zako3Pool.Initialize( parent , this );
        bulletPool.Initialize( parent , this );
        breakEffect.Initialize( parent , this );
    }

    public GameObject Spawn( EnemyType type , float x , float y , float rotation )
    {
        EnemyPool pool = GetPool( type );
        GameObject obj = pool.Get();

        if( obj == null )
            return null;

        obj.transform.position = new Vector3( x , y , 0 );
        obj.transform.rotation = Quaternion.Euler( 0 , 0 , rotation );
        obj.SetActive( true );

        return obj;
    }

    EnemyPool GetPool( EnemyType type )
    {
        switch( type )
        {
            case EnemyType.Boss:
                return bossPool;
            case EnemyType.Zako1:
                return zako1Pool;
            case EnemyType.Zako2:
                return zako2Pool;
            case EnemyType.Zako3:
                return zako3Pool;
            case EnemyType.Bullet:
                return bulletPool;
        }
        return null;
    }
}