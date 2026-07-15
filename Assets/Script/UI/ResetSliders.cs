using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class ResetSliders : MonoBehaviour
{
    [System.Serializable]
    public class SliderData
    {
        public Slider slider;
        public float defaultValue;
    }


    public SliderData[] sliderDatas;

    void Awake()
    {
        if (sliderDatas == null || sliderDatas.Length == 0)
        {
            Debug.LogError("sliderDatas が未設定です");
            return;
        }

        for (int i = 0; i < sliderDatas.Length; i++)
        {
            if (sliderDatas[i] == null)
            {
                Debug.LogError($"sliderDatas[{i}] が null です");
                continue;
            }

            if (sliderDatas[i].slider == null)
            {
                Debug.LogError($"sliderDatas[{i}].slider が未設定です");
            }
        }
    }


    public void ResetToDefault()
    {
        if (sliderDatas == null)
            return;

        foreach (var data in sliderDatas)
        {
            if (data == null)
                continue;

            if (data.slider == null)
                continue;

            data.slider.value = data.defaultValue;
        }
    }
}