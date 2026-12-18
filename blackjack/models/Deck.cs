using System;
using System.Collections.Generic;
using System.Text;

namespace blackjack.models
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
        public void Reset()
        {
            _cards.Clear();

            foreach (Card card in _template)
            {
                _cards.Add(card.Copy());
            }
            for (int i = _cards.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
            }
        }
        public Card Draw()
        {
            if (_cards.Count == 0)
            {
                Reset();
            }

            Card card = _cards[0];
            _cards.RemoveAt(0);
            return card;
        }
    }
}
