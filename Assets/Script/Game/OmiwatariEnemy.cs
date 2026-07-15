using UnityEngine;

public class OmiwatariEnemy : Enemy
{
    private float shotInterval = 0.05f; // 弾を撃つ間隔
    private float shotTimer = 0.0f; // 弾を撃つタイマー
    private float rotation = 0.0f;

    protected override void Move()
    {
        // オミワタリの移動処理
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.Self);

        // 弾を撃つ処理
        if (isActive)
        {
            shotTimer += Time.deltaTime;
            if (shotTimer > shotInterval)
            {
                shotTimer = 0.0f;
                rotation += 10.0f; // 回転角度を増加
                GameObject bullet = enemyManager.Spawn(GameEnum.EnemyType.Bullet, transform.position.x, transform.position.y, rotation);
            }
        }
    }

    protected override void NotEnemy()
    {
        shotTimer = 0.0f; // タイマーをリセット

        // オミワタリが消える処理
        gameObject.SetActive(false);
    }
}
