using UnityEngine;

public class Managers : Singleton<Managers>
{
    void Awake()
    {
        if (Instance == this)
            DontDestroyOnLoad(gameObject);
        else
            Destroy(gameObject);
    }
}
