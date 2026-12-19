using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace blackjack.models
{
    public class GameSave
    {
        public int Balance { get; set; }

        public int Bet { get; set; }

        public GameState State { get; set; }

        public string Message { get; set; } = "";

        public List<Card> PlayerCards { get; set; } = new();

        public List<Card> DealerCards { get; set; } = new();
    }
    public static class ProgressStorage
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        
        public static void Save(string path, GameSave save)
        {
            string json = JsonSerializer.Serialize(save, Options);
            File.WriteAllText(path, json);
        }

        
        public static GameSave Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Не найден файл сохранения: " + path);
            }

            string json = File.ReadAllText(path);
            GameSave? save = JsonSerializer.Deserialize<GameSave>(json, Options);

            if (save == null)
            {
                throw new InvalidDataException("Файл сохранения пустой или испорчен.");
            }

            return save;
        }
    }
}
