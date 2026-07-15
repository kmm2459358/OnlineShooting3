using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int starthp = 3;
    private int hp = 3;
    public float speed = 1.0f;
    public float colRdius = 10f;
    protected bool isActive = false;

    public EnemyManager enemyManager;

    private void OnEnable()
    {
        hp = starthp;
    }

    private void FixedUpdate()
    {
        Move();
    }

    /// <summary>
    /// 敵の移動処理
    /// </summary>
    protected virtual void Move()
    {
        transform.localPosition += Vector3.down * speed * Time.deltaTime;
    }

    protected virtual void NotEnemy()
    {
        isActive = false;
        gameObject.SetActive(false);
    }

    private void OnBecameVisible()
    {
        // 敵が画面に表示されたときの処理
        isActive = true;
    }

    private void OnBecameInvisible()
    {
        NotEnemy();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Shot") && !gameObject.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);

            hp--;
            if (hp <= 0)
            {
                NotEnemy();
            }
        }
    }
}