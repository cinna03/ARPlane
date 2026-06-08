using UnityEngine;
using UnityEngine.UI;

public class SliderController : MonoBehaviour
{
    public CanvasGroup panel;  // controls UI transparency

    public void OnSliderChanged(float value)
    {
        panel.alpha = value;   // change transparency
    }
}
