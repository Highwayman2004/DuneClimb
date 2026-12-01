using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneLoader : Singleton<SceneLoader>
{
    AsyncOperation operation;

    void Update()
    {
        if (Keyboard.current.oKey.wasPressedThisFrame)
            LoadScene("Garage");
        else if(Keyboard.current.pKey.wasPressedThisFrame)
            LoadScene("TerrainGenTest");
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSceneAsync(string sceneName)
    {
        operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;
    }

    public void ActivateLoadedScene()
    {
        operation.allowSceneActivation = true;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
