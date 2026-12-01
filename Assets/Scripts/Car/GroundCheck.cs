using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] LayerMask mask;
    [SerializeField] float distanceCheck;
    [SerializeField] float minTimeForSound;

    float time = 0;

    void Update()
    {
        if(Physics.Raycast(transform.position, Vector3.down, distanceCheck, mask))
        {
            if (time >= minTimeForSound)
                AudioManager.PlaySound("car_land");

            time = 0f;

        }
        else
        {
            time += Time.deltaTime;
        }
    }
}
