using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public int scrap = -1;
    public SerializableDictionary<string, int> upgradeLevels = new();
    
    public GameData()
    {
    }

    public void Clear()
    {
        scrap = -1;
        upgradeLevels = new();
    }
}
