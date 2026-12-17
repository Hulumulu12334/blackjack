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
    }
}
