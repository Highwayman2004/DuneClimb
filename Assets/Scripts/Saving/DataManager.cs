using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;

public class DataManager : Singleton<DataManager>
{
    const string DATA_FILE_NAME = "dune_climb.game";

    [SerializeField] bool useEncryption;
    [SerializeField] bool clearData;

    FileDataHandler<GameData> dataHandler;
    GameData gameData;

    public GameData Data => gameData;

    void Awake()
    {
        dataHandler = new FileDataHandler<GameData>(Application.persistentDataPath, DATA_FILE_NAME, useEncryption);
        LoadGame();
    }

    /*void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnload;
    }*/

    void OnApplicationQuit()
    {
        SaveGame();
    }

    /*void OnSceneUnload(Scene scene)
    {
        SceneManager.sceneUnloaded -= OnSceneUnload;
        SaveGame();
    }*/
    void OnEnable() => SceneManager.sceneUnloaded += OnSceneUnload;
    void OnDisable() => SceneManager.sceneUnloaded -= OnSceneUnload;
    void OnSceneUnload(Scene scene) => SaveGame();

    public void NewGame()
    {
        gameData = new GameData();
    }

    public void SaveGame()
    {
        dataHandler.Save(gameData);
    }

    public void LoadGame()
    {
        gameData = dataHandler.Load();

        if (gameData == null || clearData)
            NewGame();
    }

    public void ClearData()
    {
        gameData.Clear();
    }
}
