using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using TMPro;
using System.Threading.Tasks;

public class FileDataHandler<T> where T : class
{
    string dataDirPath;
    string dataFileName;
    bool useEncryption = false;
    string codeWord = "pizza";

    public FileDataHandler(string dataDirPath, string dataFileName, bool useEncryption)
    {
        this.dataDirPath = dataDirPath;
        this.dataFileName = dataFileName;
        this.useEncryption = useEncryption;
    }

    public void Save(T data)
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            string json = JsonUtility.ToJson(data, false);

            if (useEncryption)
                json = EncryptDecrypt(json);

            File.WriteAllText(fullPath, json);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving data:\n{e}");
        }
    }

    public void SaveAsync(T data)
    {
        _ = InitiateSaveAsync(data);
    }

    async Task InitiateSaveAsync(T data)
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        try
        {
            await Task.Run(() =>
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                string json = JsonUtility.ToJson(data, false);

                if (useEncryption)
                    json = EncryptDecrypt(json);

                File.WriteAllText(fullPath, json);
            });
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving data:\n{e}");
        }
    }

    public T Load()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        T loadedData = null;
        if(File.Exists(fullPath))
        {
            try
            {
                string dataToLoad = "";
                using(FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using(StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                if(useEncryption)
                    dataToLoad = EncryptDecrypt(dataToLoad);

                loadedData = JsonUtility.FromJson<T>(dataToLoad);
            }
            catch(Exception e)
            {
                Debug.LogError("Error occured when trying to load data from file: " + fullPath + "\n" + e);
            }
        }

        return loadedData;
    }

    public Task<T> LoadAsync(T defaultData)
    {
        return InitiateLoadAsync(defaultData);
    }

    async Task<T> InitiateLoadAsync(T defaultData)
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        try
        {
            if (!File.Exists(fullPath))
                return defaultData;

            string dataToLoad = await File.ReadAllTextAsync(fullPath);

            if (useEncryption)
                dataToLoad = EncryptDecrypt(dataToLoad);

            T loadedData = JsonUtility.FromJson<T>(dataToLoad);

            return loadedData;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error loading data from file: {fullPath}\n{e}");

            return defaultData;
        }
    }

    string EncryptDecrypt(string data)
    {
        char[] result = new char[data.Length];

        for (int i = 0; i < data.Length; i++)
            result[i] = (char)(data[i] ^ codeWord[i % codeWord.Length]);

        return new string(result);
    }
}
