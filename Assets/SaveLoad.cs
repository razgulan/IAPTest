using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class SaveLoad
{
    public static GameSaveData LastSavedData { get; private set; }
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    
    public static string SaveFilePath => SavePath;

    public static void Save(GameData gameData)
    {
        if (gameData == null)
        {
            //Debug.LogError("GameData is null. Cannot save.");
            return;
        }

        GameSaveData saveData = new GameSaveData
        {
            //GAMELEVEL
            gameLevelData = gameData.gameLevelData,
            gold = gameData.gold,
            block =gameData.block,
            isSoundOpen = gameData.isSoundOpen,
            soundValue = gameData.soundValue,
            lastLevelIndex =gameData.lastLevelIndex,
            isRetry = gameData.isRetry,
            totalBlockCount = gameData.totalBlockCount,
            giveGold = gameData.giveGold,

            clearBlocksCount = gameData.clearBlocksCount,
            shuffleBlocksCount = gameData.shuffleBlocksCount,
            shuffleHolesCount = gameData.shuffleHolesCount,
            removeads = gameData.removeads,
            failStack = gameData.failStack,

            completedBuildings = gameData.completedBuildings,
            buildingsPartsCompleted = gameData.buildingsPartsCompleted,
         
        };

        LastSavedData = saveData;

        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(SavePath, json);

        //Debug.Log($"Game saved to: {SavePath}");
    }

    public static void Load(GameData gameData)
    {
        if (gameData == null)
        {
            //Debug.LogError("GameData is null. Cannot load.");
            return;
        }

        if (!File.Exists(SavePath))
        {
            //Debug.LogWarning("Save file not found.");
            return;
        }



        string json = File.ReadAllText(SavePath);
        GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);


        gameData.gameLevelData = data.gameLevelData;
        gameData.gold=data.gold;
        gameData.block = data.block;
        gameData.isSoundOpen = data.isSoundOpen;
        gameData.soundValue = data.soundValue;
        gameData.lastLevelIndex = data.lastLevelIndex;
        gameData.isRetry = data.isRetry;
        gameData.totalBlockCount = data.totalBlockCount;
        gameData.giveGold = data.giveGold;

        gameData.clearBlocksCount = data.clearBlocksCount;
        gameData.shuffleHolesCount = data.shuffleHolesCount;
        gameData.shuffleBlocksCount = data.shuffleBlocksCount;
        gameData.removeads = data.removeads;
        gameData.failStack = data.failStack;

        gameData.completedBuildings = data.completedBuildings;
        gameData.buildingsPartsCompleted = data.buildingsPartsCompleted;

    }

  



}
