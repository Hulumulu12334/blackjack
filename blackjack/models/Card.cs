using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;

namespace blackjack.models
{
    public class Card
    {
        public string Rank { get; set; } = "";
        public string Title { get; set; } = "";
        public string Suit { get; set; } = "";
        public string Symbol { get; set; } = "";
        public int Value { get; set; }
        public int? LowValue { get; set; }
        public bool IsRed { get; set; }
        public bool IsHidden { get; set; }
        public bool IsFaceUp => !IsHidden;
        public Card Copy()
        {
            return new Card
            {
                Rank = Rank,
                Title = Title,
                Suit = Suit,
                Symbol = Symbol,
                Value = Value,
                LowValue = LowValue,
                IsRed = IsRed,
                IsHidden = false
            };
        }
        public Card CopyWithHidden()
        {
            Card copy = Copy();
            copy.IsHidden = IsHidden;
            return copy;
        }
        public override string ToString() => $"{Rank}{Symbol} ({Suit})";
        
    }
    public class CardFile
    {
        public string DeckName { get; set; } = "";
        public List<Card> Cards { get; set; } = new();
    }
    public static class CardLoader
    {
        public static CardFile Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Не найден файл с картами: " + path);
            }

            string json = File.ReadAllText(path);
            JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
            CardFile? file = JsonSerializer.Deserialize<CardFile>(json, options);

            if (file == null || file.Cards.Count == 0)
            {
                throw new InvalidDataException("В файле cards.json нет карт.");
            }

            return file;
        }
    }

}
