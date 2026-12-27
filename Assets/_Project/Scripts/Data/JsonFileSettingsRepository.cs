using System;
using System.IO;
using System.Text;
using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Data
{
    public interface IGameSettingsRepository
    {
        GameSettingsData Load();
        void Save(GameSettingsData settings);
        void Delete();
    }

    public sealed class JsonFileSettingsRepository : IGameSettingsRepository
    {
        private const string DefaultFileName = "tictac_settings.json";
        private readonly string _filePath;
        private readonly Func<GameSettingsData, string> _serialize;
        private readonly Func<string, GameSettingsData> _deserialize;
        private readonly Action<string> _logWarning;

        public string FilePath => _filePath;

        public JsonFileSettingsRepository(
            string customFilePath = null,
            Func<GameSettingsData, string> serialize = null,
            Func<string, GameSettingsData> deserialize = null,
            Action<string> logWarning = null)
        {
            _filePath = string.IsNullOrWhiteSpace(customFilePath)
                ? Path.Combine(Application.persistentDataPath, DefaultFileName)
                : customFilePath;
            _serialize = serialize ?? (settings => JsonUtility.ToJson(settings, true));
            _deserialize = deserialize ?? (json => JsonUtility.FromJson<GameSettingsData>(json));
            _logWarning = logWarning ?? (message => Debug.LogWarning(message));
        }

        public GameSettingsData Load()
        {
            if (!File.Exists(_filePath))
            {
                return GameSettingsData.CreateDefault();
            }

            try
            {
                string json = File.ReadAllText(_filePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return GameSettingsData.CreateDefault();
                }

                GameSettingsData loaded = _deserialize(json) ?? GameSettingsData.CreateDefault();
                loaded.Sanitize();
                return loaded;
            }
            catch (Exception ex)
            {
                _logWarning($"[TicTac] Failed to read settings file '{_filePath}': {ex.Message}");
                return GameSettingsData.CreateDefault();
            }
        }

        public void Save(GameSettingsData settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            settings.Sanitize();

            try
            {
                string directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = _serialize(settings);
                File.WriteAllText(_filePath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                _logWarning($"[TicTac] Failed to write settings file '{_filePath}': {ex.Message}");
            }
        }

        public void Delete()
        {
            if (!File.Exists(_filePath))
            {
                return;
            }

            try
            {
                File.Delete(_filePath);
            }
            catch (Exception ex)
            {
                _logWarning($"[TicTac] Failed to delete settings file '{_filePath}': {ex.Message}");
            }
        }
    }
}
