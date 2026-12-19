using System;
using System.Collections.Generic;
using System.Text;

namespace blackjack.models
{
    public enum GameState
    {
        WaitingForBet,
        PlayerTurn,
        RoundOver
    }
    public class Game
    {
        public const int MinBet = 50;
        public const int StartBalance = 1000;

        private readonly Deck _deck;

        public Game(Deck deck)
        {
            _deck = deck;
        }

        public int Balance { get; private set; } = StartBalance;

        public int Bet { get; private set; } = 50;

        public GameState State { get; private set; } = GameState.WaitingForBet;

        public List<Card> PlayerCards { get; } = new();

        public List<Card> DealerCards { get; } = new();

        public string Message { get; private set; } = "Поставьте ставку и нажмите «Раздать».";

        public int PlayerTotal => Score(PlayerCards);

        public int DealerTotal => Score(DealerCards);
        public int DealerVisibleTotal
        {
            get
            {
                List<Card> open = DealerCards.Where(card => !card.IsHidden).ToList();
                return Score(open);
            }
        }
        public bool CanBet => State == GameState.WaitingForBet;

        public bool CanHit => State == GameState.PlayerTurn && PlayerTotal < 21;

        public bool CanStand => State == GameState.PlayerTurn;

        public bool CanDouble => State == GameState.PlayerTurn && PlayerCards.Count == 2 && Balance >= Bet;
        public static int Score(List<Card> cards)
        {
            int total = 0;
            int softAces = 0;

            foreach (Card card in cards)
            {
                total += card.Value;

                if (card.LowValue.HasValue)
                {
                    softAces++;
                }
            }

            while (total > 21 && softAces > 0)
            {
                total -= 10;
                softAces--;
            }

            return total;
        }
        public void ChangeBet(int delta)
        {
            if (!CanBet)
            {
                return;
            }

            int value = Bet + delta;

            if (value < MinBet)
            {
                value = MinBet;
            }

            if (value > Balance)
            {
                value = Balance;
            }

            Bet = value;
        }
        public void StartRound()
        {
            if (!CanBet)
            {
                return;
            }

            if (Bet > Balance)
            {
                Message = "Недостаточно денег для ставки.";
                return;
            }

            PlayerCards.Clear();
            DealerCards.Clear();
            Balance -= Bet;

            PlayerCards.Add(_deck.Draw());
            DealerCards.Add(_deck.Draw());
            PlayerCards.Add(_deck.Draw());

            Card hole = _deck.Draw();
            hole.IsHidden = true;
            DealerCards.Add(hole);

            State = GameState.PlayerTurn;
            Message = "Ваш ход: возьмите карту или остановитесь.";

            if (PlayerTotal == 21)
            {
                Message = "Блэкджек с раздачи!";
                FinishRound();
            }
        }
        public void Hit()
        {
            if (!CanHit)
            {
                return;
            }

            PlayerCards.Add(_deck.Draw());

            if (PlayerTotal > 21)
            {
                Message = $"Перебор: {PlayerTotal} очков.";
                FinishRound();
            }
        }
        public void Stand()
        {
            if (State != GameState.PlayerTurn)
            {
                return;
            }

            foreach (Card card in DealerCards)
            {
                card.IsHidden = false;
            }

            while (DealerTotal < 17)
            {
                DealerCards.Add(_deck.Draw());
            }

            FinishRound();
        }
        public void Double()
        {
            if (!CanDouble)
            {
                return;
            }

            Balance -= Bet;
            Bet *= 2;
            PlayerCards.Add(_deck.Draw());

            if (PlayerTotal > 21)
            {
                Message = $"Перебор после удвоения: {PlayerTotal} очков.";
                FinishRound();
                return;
            }

            Stand();
        }
        public void NewRound()
        {
            PlayerCards.Clear();
            DealerCards.Clear();
            State = GameState.WaitingForBet;

            if (Balance < MinBet)
            {
                Balance = StartBalance;
                Message = "Деньги закончились — банк пополнен до " + StartBalance + ".";
            }
            else
            {
                Message = "Новый раунд. Поставьте ставку и нажмите «Раздать».";
            }

            if (Bet > Balance)
            {
                Bet = Balance;
            }
        }
        public GameSave ToSave()
        {
            return new GameSave
            {
                Balance = Balance,
                Bet = Bet,
                State = State,
                Message = Message,
                PlayerCards = PlayerCards.Select(card => card.CopyWithHidden()).ToList(),
                DealerCards = DealerCards.Select(card => card.CopyWithHidden()).ToList()
            };
        }

        /// <summary>Восстановить игру из сохранённого прогресса.</summary>
        public void ApplySave(GameSave save)
        {
            Balance = save.Balance;
            Bet = save.Bet;
            State = save.State;
            Message = save.Message;

            PlayerCards.Clear();
            PlayerCards.AddRange(save.PlayerCards);

            DealerCards.Clear();
            DealerCards.AddRange(save.DealerCards);
        }
        private void FinishRound()
        {
            foreach (Card card in DealerCards)
            {
                card.IsHidden = false;
            }

            int player = PlayerTotal;
            int dealer = DealerTotal;
            bool playerBlackjack = PlayerCards.Count == 2 && player == 21;
            bool dealerBlackjack = DealerCards.Count == 2 && dealer == 21;
            int payout = 0;

            if (player > 21)
            {
                Message = $"Перебор: {player} очков. Вы проиграли {Bet}.";
            }
            else if (playerBlackjack && !dealerBlackjack)
            {
                payout = Bet + Bet * 3 / 2;
                Message = $"Блэкджек! Выигрыш {Bet * 3 / 2} (3 к 2).";
            }
            else if (dealer > 21)
            {
                payout = Bet * 2;
                Message = $"У дилера перебор ({dealer}). Вы выиграли {Bet}.";
            }
            else if (player > dealer)
            {
                payout = Bet * 2;
                Message = $"Вы выиграли {Bet}: {player} против {dealer}.";
            }
            else if (player == dealer)
            {
                payout = Bet;
                Message = $"Ничья по {player} очков. Ставка возвращается.";
            }
            else
            {
                Message = $"Дилер выиграл: {dealer} против {player}. Потеряно {Bet}.";
            }

            Balance += payout;
            State = GameState.RoundOver;
        }
    }
}
