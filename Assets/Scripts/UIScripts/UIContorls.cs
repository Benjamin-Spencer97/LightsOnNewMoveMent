using UnityEngine;
using UnityEngine.UI;

public class UIContorls : MonoBehaviour
{
    public Slider slider;

    public void SetMaxValue(int maxAmount)
    {
        slider.maxValue = maxAmount;
        slider.value = maxAmount;
    }
    public void SetUIBarAmount(int BarValue)
    {
        slider.value = BarValue;
    }

}