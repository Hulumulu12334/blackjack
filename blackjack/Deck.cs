using System;
using System.Collections.Generic;
using System.Text;

namespace blackjack
{
    public class Deck
    {
        private readonly List<Card> _template;
        private readonly List<Card> _cards = new();
        private readonly Random _random = new();
        public Deck(List<Card> cards)
        {
            if (cards.Count == 0)
            {
                throw new ArgumentException("Колода не может быть пустой.", nameof(cards));
            }

            _template = cards;
            Reset();
        }
        public int Count => _cards.Count;
        public int Total => _template.Count;
    }
}
