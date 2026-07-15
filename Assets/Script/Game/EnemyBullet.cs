using UnityEngine;

public class EnemyBullet : Enemy
{
    private float slowSpeed = 0.5f;
    private float highSpeed = 4.0f;
    private float slowTimer;
    private float slowInterval = 2.0f;
    private float lerpTime = 0.3f;

    private void Awake()
    {
        slowTimer = 0f;
        speed = slowSpeed;
    }

    protected override void Move()
    {
        if (slowTimer < slowInterval + lerpTime)
        {
            slowTimer += Time.deltaTime;

            if (slowTimer > slowInterval)
            {
                speed = Mathf.Lerp(slowSpeed, highSpeed, (slowTimer - slowInterval) / lerpTime); // スピードを徐々に上げる
            }
        }

        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.Self);
    }

    protected override void NotEnemy()
    {
        //リセット
        slowTimer = 0f;
        speed = slowSpeed;

        gameObject.SetActive(false);
    }
}
