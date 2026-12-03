using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    [SerializeField] GameObject endScreen;
    [SerializeField] TMP_Text collectedScap;
    [SerializeField] bool pauseGame = true;

    void Start()
    {
        Time.timeScale = 1.0f;
        if (endScreen != null) endScreen.SetActive(false);
    }

    void OnEnable() => GoalZone.OnGoalReached += Show;
    void OnDisable() => GoalZone.OnGoalReached -= Show;


    void Show()
    {
        if (endScreen != null) endScreen.SetActive(true);
        if (collectedScap != null && ScrapManager.Instance != null)
            collectedScap.text = "Collected scrap: " + ScrapManager.Instance.TotalValue.ToString();
        if (pauseGame) Time.timeScale = 0f;
    }
}
