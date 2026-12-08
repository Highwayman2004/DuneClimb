using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Magnet : MonoBehaviour
{
    [SerializeField] XRSimpleInteractable interactable;
    [SerializeField] Transform lever;
    [SerializeField] UpgradeSO magnetUpgrade;
    [SerializeField] float maxMove;
    [SerializeField] float activateDistance;
    [SerializeField] float returnSpeed;
    [SerializeField] float collectDistance;

    Transform activeHandTrackerAnchor;
    float handStartingPos;
    float totalCalculatedPos;
    float keyboardPos;
    bool useKeyboard;

    int usesLeft = 0;

    void Start()
    {
        interactable.selectEntered.AddListener(OnHandGripSecured);
        interactable.selectExited.AddListener(OnHandRelease);

        totalCalculatedPos = 0;
        keyboardPos = 0;
        handStartingPos = 0;

        usesLeft = (int)magnetUpgrade.Value;
        interactable.gameObject.SetActive(usesLeft > 0);
    }

    public void SetForKeyboard()
    {
        useKeyboard = true;
    }

    void OnHandGripSecured(SelectEnterEventArgs args)
    {
        activeHandTrackerAnchor = args.interactorObject.transform;
        handStartingPos = -lever.parent.InverseTransformPoint(activeHandTrackerAnchor.position).y;
    }

    void OnHandRelease(SelectExitEventArgs args)
    {
        activeHandTrackerAnchor = null;
    }

    void Update()
    {
        if (useKeyboard)
        {
            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                if(usesLeft > 0)
                    Activate();
            }
        }
        else
        {
            if (activeHandTrackerAnchor != null)
            {
                ProcessLevelPositionTracking();

                if (usesLeft > 0 && totalCalculatedPos > activateDistance)
                    Activate();
            }
            else
            {
                Return();
            }
        }
    }

    void ProcessLevelPositionTracking()
    {
        Vector3 currentLocalHandPoint = lever.parent.InverseTransformPoint(activeHandTrackerAnchor.position);
        float currentHandPos = -currentLocalHandPoint.y;

        float delta = currentHandPos - handStartingPos;

        totalCalculatedPos += delta;
        totalCalculatedPos = Mathf.Clamp(totalCalculatedPos, 0, maxMove);
        lever.localPosition = new(lever.localPosition.x, -totalCalculatedPos, lever.localPosition.z);

        handStartingPos = currentHandPos;
    }

    void Return()
    {
        totalCalculatedPos -= returnSpeed * Time.deltaTime;

        totalCalculatedPos = Mathf.Max(0, totalCalculatedPos);
        lever.localPosition = new(lever.localPosition.x, -totalCalculatedPos, lever.localPosition.z);
    }

    void Activate()
    {
        usesLeft--;

        AudioManager.PlaySoundOnObject("magnet_activate", transform);

        LootManager.Instance.CollectNearby(transform.position, collectDistance);
    }
}
