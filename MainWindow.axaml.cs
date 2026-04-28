using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;

namespace GumballMachine;

public partial class MainWindow : Window
{
    private readonly GumballMachine _machine;

    public MainWindow()
    {
        InitializeComponent();
        _machine = new GumballMachine(0);
        RefreshUi();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnInsertQuarter(object? sender, RoutedEventArgs e)
    {
        _machine.InsertQuarter();
        RefreshUi();
    }

    private void OnEjectQuarter(object? sender, RoutedEventArgs e)
    {
        _machine.EjectQuarter();
        RefreshUi();
    }

    private void OnTurnCrank(object? sender, RoutedEventArgs e)
    {
        _machine.TurnCrank();
        RefreshUi();
    }

    private void OnRefill(object? sender, RoutedEventArgs e)
    {
        var box = this.FindControl<NumericUpDown>("RefillBox");
        int n = (int)(box?.Value ?? 0);
        _machine.Refill(n);
        RefreshUi();
    }

    private void RefreshUi()
    {
        var stateText = this.FindControl<TextBlock>("StateText");
        var countText = this.FindControl<TextBlock>("CountText");
        var messageText = this.FindControl<TextBlock>("MessageText");

        if (stateText != null)
        {
            stateText.Text = _machine.StateName;
            // Pick color based on the actual state object's type
            stateText.Foreground = _machine.CurrentState switch
            {
                SoldOutState    => new SolidColorBrush(Color.Parse("#ff6b6b")),
                NoQuarterState  => new SolidColorBrush(Color.Parse("#f9a825")),
                HasQuarterState => new SolidColorBrush(Color.Parse("#4a9eff")),
                SoldState       => new SolidColorBrush(Color.Parse("#66bb6a")),
                WinnerState     => new SolidColorBrush(Color.Parse("#ffd700")),
                _               => new SolidColorBrush(Colors.White)
            };
        }

        if (countText != null)
            countText.Text = _machine.Count.ToString();

        if (messageText != null)
            messageText.Text = string.IsNullOrEmpty(_machine.LastMessage)
                ? "(none yet)"
                : _machine.LastMessage;
    }
}