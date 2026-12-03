using System;
using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public static event Action OnGoalReached;
    static bool reached;

    private void OnTriggerEnter(Collider other)
    {
        if (reached) return;

        Rigidbody body = other.attachedRigidbody;
        if (body == null) return;

        if (body.transform.root.GetComponentInChildren<LootCollector>(true) == null) return;

        reached = true;
        OnGoalReached?.Invoke();
    }


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { reached = false; OnGoalReached = null; }
}
