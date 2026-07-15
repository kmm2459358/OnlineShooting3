using UnityEngine;

public class EnemyBreakEffect : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    public Sprite[] sprites;   // 0～6を入れる
    public float interval = 0.05f;

    private int index = 0;
    private float timer = 0f;
    private bool playing = false;

    void OnEnable()
    {
        index = 0;
        timer = 0f;
        playing = true;

        if( sprites.Length > 0 )
            spriteRenderer.sprite = sprites[0];
    }

    void Update()
    {
        if( !playing )
            return;

        timer += Time.deltaTime;

        if( timer < interval )
            return;

        timer = 0f;
        index++;

        if( index >= sprites.Length )
        {
            playing = false;
            gameObject.SetActive( false ); // 最後に消える
            transform.position = new Vector3(9000f,9000f,0f);
            return;
        }

        spriteRenderer.sprite = sprites[index];
    }
}