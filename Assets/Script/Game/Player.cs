using System;
using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{

    public int m_id = 0;               //サーバー・クライアントの識別.
    private float speed = 1.0f;
    public float highSpeed = 8.0f;
    public float slowSpeed = 4.0f;
    private float moveX = 7.0f;
    private float moveY = 4.5f;
    private int currentHp;
    private int maxHp = 3;
    public GameObject m_ballPrefab; //発射できるボール.
    [SerializeField] private GameObject breakPrefab;  //破壊されたときのエフェクト.
    [SerializeField] private GameObject[] hearts;  //ハートのUI.
    float m_shotTime;           //発射した時間.
    bool m_shotEnable;          //trueなら弾を撃ってok.

    private SpriteRenderer spriteRenderer;
    private Color color;

    private bool isDead = false;  //プレイヤーが死んでいるかどうかのフラグ
    private int lastDamageCount = 0;  //最後にダメージを受けたときのダメージカウント

    private float invincibleTime = 1.0f;  //無敵時間
    private bool isInvincible;  //無敵状態かどうかのフラグ
    private float blinkInterval = 0.1f;  //点滅の間隔

    private InputManager manager;

    void Start()
    {
        //InputManagerをここでゲットしてください
        manager = GameObject.Find("InputManager").GetComponent<InputManager>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            color = spriteRenderer.color;
        }

        currentHp = maxHp;
        m_shotTime = 1.0f;
        m_shotEnable = true;
        breakPrefab.SetActive(false);
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if( !manager || isDead )
            return;

        // IDに対応した入力値を得る.
        MouseData data = manager.GetMouseData(m_id);

        //低速スピード
        if (data.slowButton)
            speed = slowSpeed;
        else
            speed = highSpeed;

        Vector3 pos = transform.position;
        //Playerを動かす処理をここに記述してください
        if (data.upButton)
            pos.y += speed * Time.deltaTime;
        if (data.downButton)
            pos.y -= speed * Time.deltaTime;
        if (data.rightButton)
            pos.x += speed * Time.deltaTime;
        if (data.leftButton)
            pos.x -= speed * Time.deltaTime;

        // 両脇の壁の間だけ移動するように制限する.
        if (pos.x < -moveX)
        {
            pos.x = -moveX;
        }
        else if (pos.x > moveX)
        {
            pos.x = moveX;
        }
        if (pos.y < -moveY)
        {
            pos.y = -moveY;
        }
        else if (pos.y > moveY)
        {
            pos.y = moveY;
        }

        // 移動後の位置を再設定する.
        transform.position = pos;

        //ボタン押しでボール発射.
        m_shotTime += Time.fixedDeltaTime;
        if (m_shotEnable && data.shootButton)
        {
            if (m_shotTime > 0.05f)
            {
                GameObject ball = Instantiate(m_ballPrefab, transform.position + transform.up * 0.8f, transform.rotation) as GameObject;
                //ball.GetComponent<BallScript>().SetPlayerId(m_id);
                m_shotTime = 0;
            }
        }

        // ダメージ処理
        if (m_id != PlayerInfo.GetInstance().GetPlayerId())
        {
            if (lastDamageCount != data.damageCount)
            {
                Damage(1);

                lastDamageCount = data.damageCount;
            }
        }
        Debug.Log($"Player:{name} m_id={m_id} data.damageCount={data.damageCount} last={lastDamageCount}");
    }

    public void Damage(int value)
    {
        Debug.Log($"Damage! name={name} m_id={m_id} local={PlayerInfo.GetInstance().GetPlayerId()}");
        Debug.Log(Environment.StackTrace);
        if (isInvincible || isDead)
            return;

        currentHp -= value;
        currentHp = Mathf.Max(currentHp, 0);

        UpdateLifeUI();

        StartCoroutine(Invincible());

        if (currentHp <= 0)
        {
            breakPrefab.SetActive(true);
            isDead = true;

            Color.RGBToHSV(color, out float h, out float s, out float v);
            color = Color.HSVToRGB(h, s, v * 0.3f);
            GetComponent<SpriteRenderer>().color = color;
        }
    }

    private IEnumerator Invincible()
    {
        isInvincible = true;

        float timer = 0f;

        while (timer < invincibleTime)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(blinkInterval);

            timer += blinkInterval;
        }

        spriteRenderer.enabled = true;
        isInvincible = false;
    }

    public void SetHP(int value)
    {
        currentHp = value;

        UpdateLifeUI();

        if (currentHp <= 0)
        {
            breakPrefab.SetActive(true);
        }
    }

    private void UpdateLifeUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].SetActive(i < currentHp);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Bullet"))
            return;

        col.gameObject.SetActive(false);

        if (m_id == PlayerInfo.GetInstance().GetPlayerId())
        {
            Damage(1);
            manager.OnDamage();
        }
    }

    // このほかにも球を出す処理
    // 敵との当たり判定
    // ショットを放つときのSE
    // などもトライしてみてください

}
