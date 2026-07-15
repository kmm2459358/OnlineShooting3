using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderValueSetToText : MonoBehaviour
{
    public enum Type
    {
        valueInt, valueFloat
    }


    public Slider slider;
    public TMP_Text valueLabel;
    public string suffix;
    public Type type;

    void Update()
    {
        UpdateLabel();
    }

    public void UpdateLabel()
    {
        if (slider == null || valueLabel == null)
            return;

        switch (type)
        {
            case Type.valueInt:
                valueLabel.text = ((int)slider.value).ToString() + suffix;
                break;
            case Type.valueFloat:
                valueLabel.text = slider.value.ToString("F1") + suffix;
                break;
        }


    }
}
