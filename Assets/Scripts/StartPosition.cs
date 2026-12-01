using Unity.XR.CoreUtils;
using UnityEngine;

public class StartPosition : MonoBehaviour
{
    [SerializeField] XROrigin xrOrigin;

    void Start()
    {
        xrOrigin.MoveCameraToWorldLocation(transform.position);
    }
}
