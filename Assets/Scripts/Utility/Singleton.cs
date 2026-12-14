using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    static T instance;
    public static T Instance
    {
        get
        {
            if(instance == null)
            {
                instance = FindAnyObjectByType<T>();
            }

            return instance;
        }
    }

    protected void UpdateInstance()
    {
        if (instance == null)
        {
            instance = FindAnyObjectByType<T>();
        }
    }


    protected bool TryClaim()
    {
        if (instance == this) return true;

        if (instance == null)
        {
            foreach (T other in FindObjectsByType<T>(FindObjectsSortMode.None))
            {
                if (other != this && other.gameObject.scene.name == "DontDestroyOnLoad")
                {
                    instance = other;
                    return false;
                }
            }
            instance = this as T;
            return true;
        }
        return false;
    }
}
