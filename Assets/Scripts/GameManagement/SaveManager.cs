using System;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int version;
    public int highScore;
    public int continuationScore;
    public int characterIndex;
}

public static class SaveManager
{
    private const int CurrentVersion = 1;
    private const float WriteInterval = 5f;
    private static SaveData data;
    private static bool dirty;
    private static bool writeProtected;
    private static bool primaryIsValid;
    private static int pendingSlot = -1;
    private static float nextWrite;
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static int LoadHighScore() => Load().highScore;
    public static int LoadContinuationScore() => Load().continuationScore;
    public static int LoadCharacter() => Load().characterIndex;

    public static void SaveHighScore(int score)
    {
        SaveProgress(0, score);
        Flush();
    }

    public static void SaveCharacter(int currentIndex)
    {
        if (currentIndex < 0 || Load().characterIndex == currentIndex)
            return;

        data.characterIndex = currentIndex;
        dirty = true;
        Flush();
    }

    public static void SaveProgress(int continuationScore, int runScore)
    {
        var save = Load();
        int best = Math.Max(save.highScore, runScore);
        int continuation = Math.Max(save.continuationScore, continuationScore);
        if (best == save.highScore && continuation == save.continuationScore)
            return;

        save.highScore = best;
        save.continuationScore = continuation;
        dirty = true;
    }

    public static void FlushIfDue()
    {
        if (dirty && Time.realtimeSinceStartup >= nextWrite)
            Flush();
    }

    public static void Flush()
    {
        if (!dirty || writeProtected)
            return;

        nextWrite = Time.realtimeSinceStartup + WriteInterval;
        string path = SavePath;
        int slot = pendingSlot == 0 ? 1 : 0;
        string staging = PendingPath(path, slot);
        string backup = path + ".bak";
        try
        {
            // Alternating slots keep the last complete pending save safe through a second interruption.
            SaveFile.WritePending(staging, data);
            pendingSlot = slot;
            SaveFile.Promote(staging, path, primaryIsValid ? backup : null);

            primaryIsValid = true;
            dirty = false;
            pendingSlot = -1;
            File.Delete(PendingPath(path, 1 - slot));
        }
        catch (Exception exception) when (exception is IOException ||
                                          exception is UnauthorizedAccessException ||
                                          exception is NotSupportedException)
        {
            Debug.LogWarning($"Could not save player progress: {exception.Message}");
        }
    }

    private static class SaveFile
    {
        public static void WritePending(string staging, SaveData snapshot)
        {
            using var stream = new FileStream(staging, FileMode.Create, FileAccess.Write);
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(snapshot));
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush(true);
        }

        public static void Promote(string staging, string primary, string backup)
        {
            if (!File.Exists(primary))
            {
                File.Move(staging, primary);
                return;
            }

            try
            {
                File.Replace(staging, primary, backup);
            }
            catch (PlatformNotSupportedException)
            {
                if (backup != null)
                    File.Copy(primary, backup, true);
                File.Delete(primary);
                File.Move(staging, primary);
            }
        }
    }

    private static SaveData Load()
    {
        if (data != null)
            return data;

        string path = SavePath;
        var primary = Read(path, out DateTime primaryTime);
        var first = Read(PendingPath(path, 0), out DateTime firstTime);
        var second = Read(PendingPath(path, 1), out DateTime secondTime);
        var backup = Read(path + ".bak", out _);
        primaryIsValid = primary != null;

        if (first != null || second != null)
            pendingSlot = second == null || (first != null && firstTime > secondTime) ? 0 : 1;
        var pending = pendingSlot == 0 ? first : second;
        DateTime pendingTime = pendingSlot == 0 ? firstTime : secondTime;
        bool recoverPending = pending != null && (primary == null || pendingTime > primaryTime);
        data = (recoverPending ? pending : primary) ?? backup ?? new SaveData();
        int loadedCharacterIndex = data.characterIndex;
        if (data.characterIndex < 0)
        {
            int pendingIndex = pending?.characterIndex ?? -1;
            int primaryIndex = primary?.characterIndex ?? -1;
            data.characterIndex = pendingIndex >= 0 ? pendingIndex :
                primaryIndex >= 0 ? primaryIndex : Math.Max(0, backup?.characterIndex ?? -1);
        }
        int loadedHighScore = data.highScore;
        int loadedContinuation = data.continuationScore;
        foreach (var recovery in new[] { first, second, primary, backup })
        {
            if (recovery == null)
                continue;
            data.highScore = Math.Max(data.highScore, recovery.highScore);
            data.continuationScore = Math.Max(data.continuationScore, recovery.continuationScore);
        }

        // A missing file stays missing until the player has something to save.
        dirty = recoverPending || (primary == null && backup != null) ||
                (primary != null && primary.version != CurrentVersion) ||
                (loadedCharacterIndex < 0 && data.characterIndex > 0) ||
                loadedHighScore != data.highScore || loadedContinuation != data.continuationScore;
        data.version = CurrentVersion;
        return data;
    }

    private static string PendingPath(string path, int slot) => path + $".pending{slot}";

    private static SaveData Read(string path, out DateTime timestamp)
    {
        timestamp = DateTime.MinValue;
        try
        {
            if (!File.Exists(path))
                return null;

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json) || !json.TrimEnd().EndsWith("}", StringComparison.Ordinal))
                return null;

            if (!json.Contains("\"highScore\"") &&
                                  !json.Contains("\"continuationScore\"") &&
                                  !json.Contains("\"characterIndex\"") &&
                                  !json.Contains("\"version\""))
                return null;
            var saved = new SaveData { characterIndex = -1 };
            JsonUtility.FromJsonOverwrite(json, saved);
            if (saved.version < 0 || saved.version > CurrentVersion)
            {
                writeProtected = true;
                return null;
            }

            timestamp = File.GetLastWriteTimeUtc(path);
            saved.highScore = Math.Max(0, saved.highScore);
            saved.continuationScore = saved.version == 0
                ? saved.highScore
                : Math.Max(0, saved.continuationScore);
            return saved;
        }
        catch (Exception exception) when (exception is IOException ||
                                          exception is UnauthorizedAccessException ||
                                          exception is ArgumentException ||
                                          exception is NotSupportedException)
        {
            Debug.LogWarning($"Could not read player progress: {exception.Message}");
            if (exception is UnauthorizedAccessException)
                writeProtected = true;
            return null;
        }
    }
}
