using blackjack.models;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using static blackjack.models.Card;

namespace Blackjack;


public partial class MainWindow : Window
{
    private Game _game = null!;
    private Deck _deck = null!;

    public MainWindow()
    {
        InitializeComponent();
        LoadCards();
    }

   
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
        _game.ChangeBet(50);
        UpdateView();
    }

    private void BetDown_Click(object sender, RoutedEventArgs e)
    {
        _game.ChangeBet(-50);
        UpdateView();
    }
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog dialog = new()
        {
            Title = "Сохранить прогресс",
            Filter = "Сохранение блэкджека (*.json)|*.json|Все файлы (*.*)|*.*",
            DefaultExt = ".json",
            FileName = "blackjack_save.json"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            ProgressStorage.Save(dialog.FileName, _game.ToSave());
            MessageBox.Show("Прогресс сохранён:\n" + dialog.FileName, "Сохранение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить прогресс.\n\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Load_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Title = "Загрузить прогресс",
            Filter = "Сохранение блэкджека (*.json)|*.json|Все файлы (*.*)|*.*",
            DefaultExt = ".json"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            GameSave save = ProgressStorage.Load(dialog.FileName);
            _game.ApplySave(save);
            UpdateView();
            MessageBox.Show("Прогресс загружен:\n" + dialog.FileName, "Загрузка",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить прогресс.\n\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }


    private void UpdateView()
    {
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
