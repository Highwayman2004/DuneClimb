using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : Singleton<SceneLoader>
{
    enum SceneType
    {
        Garage,
        Main
    }

    [SerializeField] Material screenMaterial;
    [SerializeField] float loadTime;
    AsyncOperation garageOperation;
    AsyncOperation mainOperation;

    SceneType currentType = SceneType.Garage;
    bool loading = false;


    void OnEnable() => SceneManager.activeSceneChanged += OnSceneChange;
    void OnDisable() => SceneManager.activeSceneChanged -= OnSceneChange;


    void Start()
    {
        LoadSceneAsync(SceneType.Garage);
        //SceneManager.activeSceneChanged += OnSceneChange;
    }

    void OnSceneChange(Scene scene1, Scene scene2)
    {
        /*if (!gameObject.activeInHierarchy)
        {
            SceneManager.activeSceneChanged -= OnSceneChange;
            return;
        }*/

        if(loading)
            StartCoroutine(FinishLoadingAnimation());
    }

    IEnumerator FinishLoadingAnimation()
    {
        float time = 0;
        while (time < loadTime)
        {
            time += Time.deltaTime;
            screenMaterial.SetFloat("_Darkness", 1 - time / loadTime);
            yield return null;
        }

        loading = false;
        screenMaterial.SetFloat("_Darkness", 0);
    }

    void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
            LoadScene();
    }

    public void LoadScene()
    {
        if (loading)
            return;

        loading = true;
        StartCoroutine(PlayLoadSceneSequence());
    }

    void LoadSceneAsync(SceneType type)
    {
        if(type == SceneType.Main)
        {
            garageOperation = SceneManager.LoadSceneAsync(GetSceneName(SceneType.Garage));
            garageOperation.allowSceneActivation = false;
        }
        else
        {
            mainOperation = SceneManager.LoadSceneAsync(GetSceneName(SceneType.Main));
            mainOperation.allowSceneActivation = false;
        }
    }

    IEnumerator PlayLoadSceneSequence()
    {
        float time = 0;
        while(time < loadTime)
        {
            time += Time.deltaTime;
            screenMaterial.SetFloat("_Darkness", time / loadTime);
            yield return null;
        }

        screenMaterial.SetFloat("_Darkness", 1);
        currentType = GetNextScene(currentType);
        GetOperation(currentType).allowSceneActivation = true;
        LoadSceneAsync(currentType);
    }

    string GetSceneName(SceneType type)
    {
        return type switch
        {
            SceneType.Garage => "Garage",
            SceneType.Main => "TerrainGenTest",
            _ => ""
        };
    }

    SceneType GetNextScene(SceneType type)
    {
        return type switch
        {
            SceneType.Garage => SceneType.Main,
            SceneType.Main => SceneType.Garage,
            _ => SceneType.Main
        };
    }

    AsyncOperation GetOperation(SceneType type)
    {
        return type switch
        {
            SceneType.Main => mainOperation,
            SceneType.Garage => garageOperation,
            _ => null
        };
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
