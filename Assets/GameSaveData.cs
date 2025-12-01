using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    public int gameLevelData;
    public int gold;
    public int block;

    public bool isSoundOpen;
    public float soundValue;
    public int lastLevelIndex;
    public bool isRetry;

    public int totalBlockCount;
    public int giveGold;

    public int clearBlocksCount;
    public int shuffleHolesCount;
    public int shuffleBlocksCount;
    public bool removeads;
    public int failStack;

    public List<bool> completedBuildings;
    public List<bool> buildingsPartsCompleted;

}
