using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class EndScreen : MonoBehaviour
{
    [SerializeField] GameObject endScreen;
    [SerializeField] TMP_Text collectedScap;
    [SerializeField] bool pauseGame = true;
    [Space]
    [SerializeField] InputActionProperty gripLeftAction;
    [SerializeField] InputActionProperty gripRightAction;

    bool ended = false;
    bool canContinue = false;

    void Start()
    {
        Time.timeScale = 1.0f;
        if (endScreen != null) endScreen.SetActive(false);
    }

    void Update()
    {
        if (!ended)
        {
            if(Keyboard.current.oKey.wasPressedThisFrame)
                Show();

            return;
        }

        if (Keyboard.current.oKey.wasPressedThisFrame)
            SceneLoader.Instance.LoadScene();

        if (!canContinue)
        {
            if (!gripLeftAction.action.IsPressed() && !gripRightAction.action.IsPressed())
                canContinue = true;
            else
                return;
        }

        if(gripLeftAction.action.IsPressed() && gripRightAction.action.IsPressed())
        {
            SceneLoader.Instance.LoadScene();
        }
    }

    void OnEnable() => GoalZone.OnGoalReached += Show;
    void OnDisable() => GoalZone.OnGoalReached -= Show;


    void Show()
    {
        ended = true;

        if (endScreen != null) endScreen.SetActive(true);
        if (collectedScap != null && ScrapManager.Instance != null)
            collectedScap.text = "Collected scrap: " + ScrapManager.Instance.TotalValue.ToString();
        if (pauseGame) Time.timeScale = 0f;
    }
}
