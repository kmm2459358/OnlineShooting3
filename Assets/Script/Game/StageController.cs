using TMPro;
using Unity.Hierarchy;
using UnityEngine;
using static GameEnum;

public class StageController : MonoBehaviour
{
    //public int distance = 3600;
    private int spawnTimer = 0;
    private int spawnInterval = 80;

    public EnemyManager enemyManager;
    [SerializeField] private TextMeshProUGUI textMeshPro;

    void Start()
    {
        enemyManager.InitializePools( transform );

        Random.InitState( 12345 ); // 固定シード
    }

    void FixedUpdate()
    {
        spawnTimer++;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0;

            float x = Random.Range(-7f, 7f);
            float rot = Random.Range(-20f, 21f);

            enemyManager.Spawn(EnemyType.Zako1, x, 7, rot);

            // 徐々にスポーンを速くする
            if (spawnInterval > 60)
                spawnInterval--;
        }
    }
}