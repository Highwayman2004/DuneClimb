using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class Managers : Singleton<Managers>
{
    void Awake()
    {
        if (TryClaim())
        {
            DontDestroyOnLoad(gameObject);
            return;
        }


        foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>())
            behaviour.enabled = false;
        Destroy(gameObject);

        /*if (Instance == this)
            DontDestroyOnLoad(gameObject);
        else
            Destroy(gameObject);*/
    }
}
