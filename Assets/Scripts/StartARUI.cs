using UnityEngine;

public class StartARUI : MonoBehaviour
{
    public GameObject welcomePanel;
    public GameObject colorPanel;

    public void StartAR()
    {
        welcomePanel.SetActive(false);
        colorPanel.SetActive(true);
    }
}
