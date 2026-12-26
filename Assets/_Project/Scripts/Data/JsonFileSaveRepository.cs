using System;
using System.IO;
using System.Text;
using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Data
{
    public interface IGameSaveRepository
    {
        bool HasSave();
        GameSaveSnapshot Load();
        void Save(GameSaveSnapshot snapshot);
        void DeleteSave();
    }

    public sealed class JsonFileSaveRepository : IGameSaveRepository
    {
        private const string DefaultFileName = "el_servicio_save.json";
        private readonly string _filePath;
        private readonly Func<GameSaveSnapshot, string> _serialize;
        private readonly Func<string, GameSaveSnapshot> _deserialize;
        private readonly Action<string> _logWarning;

        public string FilePath => _filePath;

        public JsonFileSaveRepository(
            string customFilePath = null,
            Func<GameSaveSnapshot, string> serialize = null,
            Func<string, GameSaveSnapshot> deserialize = null,
            Action<string> logWarning = null)
        {
            _filePath = string.IsNullOrWhiteSpace(customFilePath)
                ? Path.Combine(Application.persistentDataPath, DefaultFileName)
                : customFilePath;
            _serialize = serialize ?? (snapshot => JsonUtility.ToJson(snapshot, true));
            _deserialize = deserialize ?? (json => JsonUtility.FromJson<GameSaveSnapshot>(json));
            _logWarning = logWarning ?? (message => Debug.LogWarning(message));
        }

        public bool HasSave()
        {
            return File.Exists(_filePath);
        }

        public GameSaveSnapshot Load()
        {
            if (!File.Exists(_filePath))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(_filePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return null;
                }

                return _deserialize(json);
            }
            catch (Exception ex)
            {
                _logWarning($"[ElServicio] Failed to read save file '{_filePath}': {ex.Message}");
                return null;
            }
        }

        public void Save(GameSaveSnapshot snapshot)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            try
            {
                string directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = _serialize(snapshot);
                File.WriteAllText(_filePath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                _logWarning($"[ElServicio] Failed to write save file '{_filePath}': {ex.Message}");
            }
        }

        public void DeleteSave()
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
                _logWarning($"[ElServicio] Failed to delete save file '{_filePath}': {ex.Message}");
            }
        }
    }
}
