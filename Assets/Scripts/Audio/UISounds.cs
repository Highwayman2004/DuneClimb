using UnityEngine;

public class UISounds : MonoBehaviour
{
    public void PlayClick()
    {
        AudioManager.PlaySound("button_click");
    }
}