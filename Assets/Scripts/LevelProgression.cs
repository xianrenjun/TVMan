using UnityEngine;

public static class LevelProgression
{
    public const int BaseLevelCount = 16;
    public const int EndlessVisibleLevel = BaseLevelCount + 1;

    public static int GetRawLevel()
    {
        return PlayerPrefs.GetInt("Level", 0);
    }

    public static int GetDisplayLevelNumber()
    {
        return GetRawLevel() + 1;
    }

    public static int GetChallengeLevelNumber()
    {
        int rawLevel = GetRawLevel();
        if (rawLevel < BaseLevelCount)
        {
            return rawLevel + 1;
        }

        return Random.Range(2, BaseLevelCount + 1);
    }

    public static int GetChallengeLevelIndex()
    {
        return Mathf.Clamp(GetChallengeLevelNumber() - 1, 0, BaseLevelCount - 1);
    }
}
