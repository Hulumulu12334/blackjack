using blackjack.models;
using System.IO;
using System.Windows;
using static blackjack.models.Card;

namespace Blackjack;

/// <summary>
/// Главное окно игры. Здесь кнопки связаны с правилами из класса Game,
/// а карты из колоды показываются на столе.
/// </summary>
public partial class MainWindow : Window
{
    private Game _game = null!;
    private Deck _deck = null!;

    public MainWindow()
    {
        InitializeComponent();
        LoadCards();
    }

    /// <summary>
    /// Загрузка карт из файла cards.json, который лежит рядом с программой.
    /// Если файл не найден или испорчен — показываем сообщение и закрываемся.
    /// </summary>
    private void LoadCards()
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cards.json");

        try
        {
            CardFile file = CardLoader.Load(path);
            _deck = new Deck(file.Cards);
            _game = new Game(_deck);
            UpdateView();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить карты из cards.json.\n\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
        }
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        _game.StartRound();
        UpdateView();
    }

    private void Hit_Click(object sender, RoutedEventArgs e)
    {
        _game.Hit();
        UpdateView();
    }

    private void Stand_Click(object sender, RoutedEventArgs e)
    {
        _game.Stand();
        UpdateView();
    }

    private void Double_Click(object sender, RoutedEventArgs e)
    {
        _game.Double();
        UpdateView();
    }

    private void NewRound_Click(object sender, RoutedEventArgs e)
    {
        _game.NewRound();
        UpdateView();
    }

    private void BetUp_Click(object sender, RoutedEventArgs e)
    {
        _game.ChangeBet(10);
        UpdateView();
    }

    private void BetDown_Click(object sender, RoutedEventArgs e)
    {
        _game.ChangeBet(-10);
        UpdateView();
    }

    /// <summary>
    /// Обновление всех надписей и карт на экране после каждого хода.
    /// </summary>
    private void UpdateView()
    {
        // Списки карт перезаписываются целиком — так проще, чем следить за изменениями.
        DealerCardsList.ItemsSource = null;
        DealerCardsList.ItemsSource = _game.DealerCards;

        PlayerCardsList.ItemsSource = null;
        PlayerCardsList.ItemsSource = _game.PlayerCards;

        BalanceText.Text = _game.Balance.ToString();
        BetText.Text = _game.Bet.ToString();
        MessageText.Text = _game.Message;

        PlayerTotalText.Text = "Очки: " + _game.PlayerTotal;

        if (_game.State == GameState.RoundOver)
        {
            DealerTotalText.Text = "Очки: " + _game.DealerTotal;
        }
        else
        {
            DealerTotalText.Text = "Очки: " + _game.DealerVisibleTotal + " + ?";
        }

        StatusText.Text = _game.State switch
        {
            GameState.WaitingForBet => "Ожидание ставки",
            GameState.PlayerTurn => "Ваш ход",
            _ => "Раунд окончен"
        };

        StartButton.IsEnabled = _game.CanBet;
        HitButton.IsEnabled = _game.CanHit;
        StandButton.IsEnabled = _game.CanStand;
        DoubleButton.IsEnabled = _game.CanDouble;
        BetUpButton.IsEnabled = _game.CanBet;
        BetDownButton.IsEnabled = _game.CanBet;
    }
}
