using System;
using System.IO;
using Unity.Profiling;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Core.Save
{
    /// <summary>
    /// Versioned JSON save under persistentDataPath.
    /// Atomic write: write temp → replace destination (never leave a half-written primary file).
    /// </summary>
    public sealed class SaveService : ISaveService
    {
        const string FileName = "autosim_save.json";
        const string TempSuffix = ".tmp";
        const string BackupSuffix = ".bak";

        readonly string _path;
        GameSaveData _data = new GameSaveData();

        public SaveService() : this(Path.Combine(Application.persistentDataPath, FileName))
        {
        }

        public SaveService(string absolutePath)
        {
            _path = absolutePath;
        }

        public bool HasSave => File.Exists(_path);
        public GameSaveData Data => _data;

        public void LoadOrCreate(GameSaveData defaultData)
        {
            if (!HasSave)
            {
                _data = defaultData ?? GameSaveData.CreateDefault(500, 12f, 800);
                Save();
                Log.Info("Save", $"Created new save at {_path}");
                return;
            }

            try
            {
                string json = File.ReadAllText(_path);
                GameSaveData loaded = JsonUtility.FromJson<GameSaveData>(json);
                if (loaded == null)
                    throw new InvalidDataException("Null save payload");

                _data = Migrate(loaded);
                Log.Info("Save", $"Loaded schema v{_data.SchemaVersion} from {_path}");
            }
            catch (Exception ex)
            {
                Log.Warn("Save", $"Load failed ({ex.Message}); trying backup / default.");
                if (TryLoadBackup(out GameSaveData backup))
                {
                    _data = Migrate(backup);
                }
                else
                {
                    _data = defaultData ?? GameSaveData.CreateDefault(500, 12f, 800);
                    Save();
                }
            }
        }

        static readonly ProfilerMarker SaveMarker = new ProfilerMarker("AutoSim.Save");

        public void Save()
        {
            SaveMarker.Begin();
            try
            {
            if (_data == null)
                _data = GameSaveData.CreateDefault(500, 12f, 800);

            _data.SavedUtcTicks = DateTime.UtcNow.Ticks;
            if (_data.SchemaVersion <= 0)
                _data.SchemaVersion = GameSaveData.CurrentSchemaVersion;

            string json = JsonUtility.ToJson(_data, prettyPrint: true);
            string dir = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string tempPath = _path + TempSuffix;
            string backupPath = _path + BackupSuffix;

            File.WriteAllText(tempPath, json);

            try
            {
                if (File.Exists(_path))
                {
                    // Atomic replace with backup of previous good file.
                    File.Replace(tempPath, _path, backupPath, ignoreMetadataErrors: true);
                }
                else
                {
                    File.Move(tempPath, _path);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Save", $"Atomic replace failed ({ex.Message}); falling back to copy.");
                try
                {
                    if (File.Exists(_path))
                        File.Copy(_path, backupPath, overwrite: true);
                    File.Copy(tempPath, _path, overwrite: true);
                    if (File.Exists(tempPath))
                        File.Delete(tempPath);
                }
                catch (Exception ex2)
                {
                    Log.Error("Save", $"Fallback save failed: {ex2.Message}");
                }
            }
            }
            finally
            {
                SaveMarker.End();
            }
        }

        public void DeleteSave()
        {
            TryDelete(_path);
            TryDelete(_path + TempSuffix);
            TryDelete(_path + BackupSuffix);
            _data = GameSaveData.CreateDefault(500, 12f, 800);
        }

        bool TryLoadBackup(out GameSaveData data)
        {
            data = null;
            string backupPath = _path + BackupSuffix;
            if (!File.Exists(backupPath))
                return false;

            try
            {
                data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(backupPath));
                return data != null;
            }
            catch
            {
                return false;
            }
        }

        static GameSaveData Migrate(GameSaveData loaded)
        {
            if (loaded.OwnedUpgradeIds == null)
                loaded.OwnedUpgradeIds = Array.Empty<string>();
            if (loaded.UnlockedIds == null || loaded.UnlockedIds.Length == 0)
                loaded.UnlockedIds = new[] { "unlock_base" };
            if (loaded.DaySummary == null)
                loaded.DaySummary = new EndOfDaySummary();
            if (loaded.Settings == null)
                loaded.Settings = new PlayerSettingsData();
            if (loaded.DayIndex < 1)
                loaded.DayIndex = Math.Max(1, loaded.DaySummary.DayIndex);

            if (loaded.SchemaVersion < GameSaveData.CurrentSchemaVersion)
                loaded.SchemaVersion = GameSaveData.CurrentSchemaVersion;

            return loaded;
        }

        static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
                // ignore
            }
        }
    }
}
