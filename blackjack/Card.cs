using System;
using System.Collections.Generic;
using System.Text;

namespace blackjack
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
        public override string ToString() => $"{Rank}{Symbol} ({Suit})";
    }

}
