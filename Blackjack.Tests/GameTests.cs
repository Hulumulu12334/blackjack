using System.IO;
using System.Text.Json;
using Blackjack.Models;

namespace Blackjack.Tests;

/// <summary>
/// Тесты подсчёта очков, колоды и правил игры.
/// </summary>
public class GameTests
{
    private static List<Card> MakeDeck()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "cards.json");
        CardFile file = CardLoader.Load(path);
        return file.Cards;
    }

    private static Card MakeCard(string rank, int value, int? lowValue = null)
    {
        return new Card
        {
            Rank = rank,
            Title = rank,
            Suit = "Пики",
            Symbol = "♠",
            Value = value,
            LowValue = lowValue
        };
    }

    [Fact]
    public void CardsFileHasFiftyTwoCards()
    {
        List<Card> cards = MakeDeck();

        Assert.Equal(52, cards.Count);
        Assert.Equal(4, cards.Select(card => card.Suit).Distinct().Count());
        Assert.Equal(13, cards.Select(card => card.Rank).Distinct().Count());
    }

    [Fact]
    public void CardsFileHasAllRanks()
    {
        List<Card> cards = MakeDeck();
        string[] expected = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

        foreach (string rank in expected)
        {
            Assert.Contains(cards, card => card.Rank == rank);
        }
    }

    [Fact]
    public void SimpleSumIsCorrect()
    {
        List<Card> cards = new() { MakeCard("10", 10), MakeCard("7", 7) };

        Assert.Equal(17, Game.Score(cards));
    }

    [Fact]
    public void AceCountsAsElevenWhenItFits()
    {
        List<Card> cards = new() { MakeCard("A", 11, 1), MakeCard("9", 9) };

        Assert.Equal(20, Game.Score(cards));
    }

    [Fact]
    public void AceBecomesOneOnOverflow()
    {
        List<Card> cards = new() { MakeCard("A", 11, 1), MakeCard("9", 9), MakeCard("5", 5) };

        Assert.Equal(15, Game.Score(cards));
    }

    [Fact]
    public void TwoAcesAreTwelve()
    {
        List<Card> cards = new() { MakeCard("A", 11, 1), MakeCard("A", 11, 1) };

        Assert.Equal(12, Game.Score(cards));
    }

    [Fact]
    public void DeckGivesCardsAndRefillsItself()
    {
        Deck deck = new(MakeDeck());
        int total = deck.Total;

        for (int i = 0; i < total; i++)
        {
            deck.Draw();
        }

        Assert.Equal(0, deck.Count);

        // Колода кончилась — следующая карта берётся из заново перемешанной колоды.
        Card card = deck.Draw();
        Assert.NotNull(card);
        Assert.Equal(total - 1, deck.Count);
    }

    [Fact]
    public void StartRoundTakesBetAndDealsTwoCards()
    {
        Game game = new(new Deck(MakeDeck()));
        int bet = game.Bet;

        game.StartRound();

        Assert.Equal(2, game.PlayerCards.Count);
        Assert.Equal(2, game.DealerCards.Count);
        Assert.True(game.Balance <= Game.StartBalance - bet + bet * 5 / 2);

        // Если с раздачи пришёл блэкджек, раунд сразу закрывается,
        // иначе игра ждёт хода игрока и вторая карта дилера закрыта.
        if (game.State == GameState.PlayerTurn)
        {
            Assert.True(game.DealerCards[1].IsHidden);
        }
        else
        {
            Assert.Equal(GameState.RoundOver, game.State);
        }
    }

    [Fact]
    public void PlayerCanHitAndGetCard()
    {
        Game game = new(new Deck(MakeDeck()));
        game.StartRound();

        game.Hit();

        Assert.Equal(3, game.PlayerCards.Count);
    }

    [Fact]
    public void StandRevealsDealerCardsAndDealerTakesToSeventeen()
    {
        Game game = new(new Deck(MakeDeck()));
        game.StartRound();

        game.Stand();

        Assert.All(game.DealerCards, card => Assert.False(card.IsHidden));
        Assert.True(game.DealerTotal >= 17 || game.DealerTotal > 21);
        Assert.Equal(GameState.RoundOver, game.State);
    }

    [Fact]
    public void BetCannotBeLowerThanMinimum()
    {
        Game game = new(new Deck(MakeDeck()));

        for (int i = 0; i < 20; i++)
        {
            game.ChangeBet(-10);
        }

        Assert.Equal(Game.MinBet, game.Bet);
    }

    [Fact]
    public void NewRoundReturnsToBetting()
    {
        Game game = new(new Deck(MakeDeck()));
        game.StartRound();
        game.Stand();

        game.NewRound();

        Assert.Equal(GameState.WaitingForBet, game.State);
        Assert.Empty(game.PlayerCards);
        Assert.Empty(game.DealerCards);
    }

    [Fact]
    public void BrokenJsonThrowsError()
    {
        string path = Path.Combine(Path.GetTempPath(), "broken_cards.json");
        File.WriteAllText(path, "{ \"cards\": [] }");

        Assert.Throws<InvalidDataException>(() => CardLoader.Load(path));
        File.Delete(path);
    }
}
