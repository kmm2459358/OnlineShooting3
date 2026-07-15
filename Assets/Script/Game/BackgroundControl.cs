using UnityEngine;
using UnityEngine.UI;

//背景スクロール

public class BackgroundControl : MonoBehaviour
{
    [System.Serializable]
    public class BackgroundLayer
    {
        public Image image;
        public float scrollSpeed = 50f;
        public float loopHeight = 1080f;
    }

    public BackgroundLayer[] layers;

    void Update()
    {
        Scroll();
        Loop();
    }

    void Scroll()
    {
        for( int i = 0 ; i < layers.Length ; i++ )
        {
            if( layers[i].image == null )
                continue;

            RectTransform rt = layers[i].image.rectTransform;

            rt.anchoredPosition += Vector2.down * layers[i].scrollSpeed * Time.deltaTime;
        }
    }

    void Loop()
    {
        for( int i = 0 ; i < layers.Length ; i++ )
        {
            if( layers[i].image == null )
                continue;

            RectTransform rt = layers[i].image.rectTransform;

            float loopHeight = layers[i].loopHeight;

            if( rt.anchoredPosition.y <= -loopHeight )
            {
                float maxY = FindMaxY( i );

                rt.anchoredPosition = new Vector2(
                    rt.anchoredPosition.x ,
                   0
                );
            }
        }
    }

    float FindMaxY( int ignoreIndex )
    {
        float maxY = float.MinValue;

        for( int i = 0 ; i < layers.Length ; i++ )
        {
            if( layers[i].image == null )
                continue;

            float y = layers[i].image.rectTransform.anchoredPosition.y;

            if( y > maxY )
                maxY = y;
        }

        return maxY;
    }
}