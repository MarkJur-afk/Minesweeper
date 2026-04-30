using Minesweeper.Models;

namespace Minesweeper;

public partial class MainPage : ContentPage
{
    private Game? _game;
    private Button[,]? _buttons;
    private IDispatcherTimer? _timer;
    private int _seconds;
    private bool _flagMode = false;

    private readonly List<Theme> _themes = new()
    {
        new Theme("Hele",
            Colors.LightGrey, Colors.Black,
            Colors.Silver, Colors.WhiteSmoke,
            "OpenSansRegular"),
        new Theme("Tume",
            Color.FromArgb("#1e1e2e"), Colors.White,
            Color.FromArgb("#313244"), Color.FromArgb("#45475a"),
            "OpenSansRegular"),
        new Theme("Roheline",
            Color.FromArgb("#d8f3dc"), Colors.DarkGreen,
            Color.FromArgb("#95d5b2"), Color.FromArgb("#b7e4c7"),
            "OpenSansRegular")
    };

    public MainPage()
    {
        InitializeComponent();

        ThemePicker.ItemsSource = _themes;
        ThemePicker.SelectedIndexChanged += (s, e) =>
        {
            if (ThemePicker.SelectedItem is Theme t)
                t.Apply(this);
        };
        ThemePicker.SelectedIndex = 0;
    }

    private void OnNewGameClicked(object sender, EventArgs e)
    {
        string name = string.IsNullOrWhiteSpace(PlayerNameEntry.Text)
            ? "Mängija" : PlayerNameEntry.Text;

        var theme = (Theme)ThemePicker.SelectedItem!;
        var player = new Player(name);

        _game = new Game(player, theme);
        _seconds = 0;
        _flagMode = false;

        TimerLabel.Text = "⏱ 0s";
        StatusLabel.Text = $"{name}, leia kõik miinid!";
        MineLabel.Text = $"💣 {_game.MineCount}";
        FlagModeButton.Text = "🚩 Lipp: OFF";
        FlagModeButton.BackgroundColor = Colors.Transparent;

        BuildBoard();
        StartTimer();
    }

    private void OnFlagModeClicked(object sender, EventArgs e)
    {
        _flagMode = !_flagMode;
        FlagModeButton.Text = _flagMode ? "🚩 Lipp: ON" : "🚩 Lipp: OFF";
        FlagModeButton.BackgroundColor = _flagMode
            ? Colors.OrangeRed : Colors.Transparent;
    }

    private void BuildBoard()
    {
        if (_game == null) return;

        var theme = (Theme)ThemePicker.SelectedItem!;

        BoardGrid.Children.Clear();
        BoardGrid.RowDefinitions.Clear();
        BoardGrid.ColumnDefinitions.Clear();

        _buttons = new Button[_game.Rows, _game.Cols];

        for (int r = 0; r < _game.Rows; r++)
            BoardGrid.RowDefinitions.Add(new RowDefinition { Height = 36 });
        for (int c = 0; c < _game.Cols; c++)
            BoardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = 36 });

        for (int r = 0; r < _game.Rows; r++)
        {
            for (int c = 0; c < _game.Cols; c++)
            {
                var btn = new Button
                {
                    Text = "",
                    FontSize = 13,
                    Padding = 0,
                    Margin = 0,
                    BackgroundColor = theme.CellColor,
                    TextColor = theme.TextColor,
                    CornerRadius = 4
                };

                int row = r, col = c;
                btn.Clicked += (s, e) => OnCellTapped(row, col);

                Grid.SetRow(btn, r);
                Grid.SetColumn(btn, c);
                BoardGrid.Children.Add(btn);
                _buttons[r, c] = btn;
            }
        }
    }

    private void OnCellTapped(int row, int col)
    {
        if (_game == null || _game.IsOver) return;

        if (_flagMode)
        {
            _game.ToggleFlag(row, col);
            MineLabel.Text = $"💣 {_game.MineCount - _game.FlagCount}";
            RefreshBoard();
            return;
        }

        bool alive = _game.Reveal(row, col);
        RefreshBoard();

        if (!alive)
        {
            StopTimer();
            RevealAllMines();
            DisplayAlert("💥 Mäng läbi!",
                $"{_game.CurrentPlayer.Name}, sa astusid miinile!\nAeg: {_seconds}s", "OK");
            StatusLabel.Text = "💥 Miinile astutud!";
        }
        else if (_game.IsWon)
        {
            StopTimer();
            DisplayAlert("🎉 Võit!",
                $"{_game.CurrentPlayer.Name}, said hakkama!\nAeg: {_seconds}s", "OK");
            StatusLabel.Text = "🎉 Võitsid!";
        }
    }

    private void RefreshBoard()
    {
        if (_game == null || _buttons == null) return;

        var theme = (Theme)ThemePicker.SelectedItem!;

        for (int r = 0; r < _game.Rows; r++)
        {
            for (int c = 0; c < _game.Cols; c++)
            {
                var cell = _game.Board[r, c];
                var btn = _buttons[r, c];

                if (cell.IsFlagged && !cell.IsRevealed)
                {
                    btn.Text = "🚩";
                    btn.BackgroundColor = theme.CellColor;
                }
                else if (!cell.IsRevealed)
                {
                    btn.Text = "";
                    btn.BackgroundColor = theme.CellColor;
                }
                else if (cell.IsMine)
                {
                    btn.Text = "💣";
                    btn.BackgroundColor = Colors.Red;
                }
                else
                {
                    btn.BackgroundColor = theme.RevealedColor;
                    btn.Text = cell.AdjacentMines > 0
                        ? cell.AdjacentMines.ToString() : "";
                    btn.TextColor = GetNumberColor(cell.AdjacentMines);
                }
            }
        }
    }

    private void RevealAllMines()
    {
        if (_game == null || _buttons == null) return;

        for (int r = 0; r < _game.Rows; r++)
            for (int c = 0; c < _game.Cols; c++)
                if (_game.Board[r, c].IsMine)
                {
                    _buttons[r, c].Text = "💣";
                    _buttons[r, c].BackgroundColor = Colors.OrangeRed;
                }
    }

    private Color GetNumberColor(int n) => n switch
    {
        1 => Colors.Blue,
        2 => Colors.Green,
        3 => Colors.Red,
        4 => Colors.DarkBlue,
        5 => Colors.DarkRed,
        _ => Colors.Purple
    };

    private void StartTimer()
    {
        StopTimer();
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (s, e) =>
        {
            _seconds++;
            TimerLabel.Text = $"⏱ {_seconds}s";
        };
        _timer.Start();
    }

    private void StopTimer()
    {
        _timer?.Stop();
        _timer = null;
    }
}