using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private TapToPlaceOnce placementScript;

    public void SetColorRed()    { ApplyColor(Color.red); }
    public void SetColorBlue()   { ApplyColor(Color.blue); }
    public void SetColorGreen()  { ApplyColor(Color.green); }
    public void SetColorYellow() { ApplyColor(Color.yellow); }

    private void ApplyColor(Color color)
    {
        GameObject obj = placementScript.GetSpawnedObject();
        if (obj == null) return;

        Renderer renderer = obj.GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
        }
    }
}