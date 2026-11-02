using System.IO;
using UnityEngine;

public static class SaveManager
{
    private static string savePath = Application.persistentDataPath + "/save.json";

    public static void SaveHighScore(int score)
    {
        SaveData data = Load();
        data.highScore = score;
        Save(data);
    }

    private static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }
    private static SaveData Load()
    {
        if (!File.Exists(savePath))
            return new SaveData();

        string json = File.ReadAllText(savePath);
        return JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
    }
    // Load the player's high score from the save file
    public static int LoadHighScore()
    {
        return Load().highScore;
    }

    public static void SaveCharacter(int currentIndex)
    {
        SaveData data = Load();
        data.characterIndex = currentIndex;
        Save(data);

        Debug.Log(currentIndex + " index character saved");
    }

    // Load the selected character from the save file
    public static int LoadCharacter()
    {
        return Load().characterIndex;
    }
}