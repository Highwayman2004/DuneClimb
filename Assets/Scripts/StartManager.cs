using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class StartManager : MonoBehaviour
{
    [SerializeField] XRSimpleInteractable interactable;

    void Start()
    {
        interactable.selectEntered.AddListener(OnHandGripSecured);
    }

    void OnHandGripSecured(SelectEnterEventArgs args)
    {
        SceneLoader.Instance.LoadScene();
    }
}
