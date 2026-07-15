using System.Collections.Generic;
using UnityEngine;
using static GameEnum;

[System.Serializable]
public class EnemyPool
{
    public EnemyType type;
    public GameObject prefab;
    public int maxCount = 10;
    public int hp = 1;
    public float speed = 3;
    public float radius = 5;

    public GameObject[] pool;
    public Enemy[] enemy;

    public void Initialize( Transform parent , EnemyManager manager )
    {
        pool = new GameObject[maxCount];
        enemy = new Enemy[maxCount];

        for( int i = 0 ; i < maxCount ; i++ )
        {
            GameObject obj = GameObject.Instantiate( prefab , parent );
            obj.SetActive( false );
            pool[i] = obj ;
            enemy[i] = obj.GetComponent<Enemy>();
            if (prefab.name != "EnemyBreak")
                enemy[i].enemyManager = manager;
        }
    }

    public GameObject Get()
    {
        for( int i = 0 ; i < pool.Length ; i++ )
        {
            if( !pool[i].activeInHierarchy )
                return pool[i];
        }

        return null; // 空きなし
    }
}