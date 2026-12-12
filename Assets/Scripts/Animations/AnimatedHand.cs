using UnityEngine;
using UnityEngine.InputSystem;

public class AnimatedHand : MonoBehaviour
{
    [SerializeField] Animator handAnimator;
    [SerializeField] InputActionProperty gripAnimationAction;

    void Update()
    {
        float triggerValue = gripAnimationAction.action.ReadValue<float>();
        handAnimator.SetFloat("Grip", triggerValue);
    }
}
