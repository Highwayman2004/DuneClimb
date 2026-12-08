using UnityEngine;

public class DesertAmbience : MonoBehaviour
{
    private AudioSource windSound;

    void Start()
    {
        windSound = AudioManager.PlaySound(
            "desert_wind", true
        );

        if (windSound != null)
        {
            windSound.spatialBlend = 0f;
        }
    }

    void OnDestroy()
    {
        if (windSound != null)
        {
            Destroy(windSound.gameObject);
        }
    }
}