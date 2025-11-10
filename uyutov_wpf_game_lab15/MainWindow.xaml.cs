using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;


namespace uyutov_wpf_game_lab15;

public partial class MainWindow : Window {
    private const int _TotalPairs = 10;
    private DispatcherTimer _timer = new();
    private int _tenthOfSecond;
    private int _matchesFound;

   private  Random random = new Random();
    private TextBlock _lastTextBlockClicked;
    private bool _findinMatch = false;
    public MainWindow() {
        InitializeComponent();
        SetUpGame();
    }

    private void Timer_Tick(object? sender, EventArgs e) {
        _tenthOfSecond++;
        timerText.Text = $"{_tenthOfSecond / 10F:0.0s}";
        if(_matchesFound == _TotalPairs) {
            _timer.Stop();
            timerText.Text = " - Play again?";
        }
    }

    private void SetUpGame() {
        List<string> animalEmoji = new List<string>()
        {
            "😺", "😺",
            "🙈", "🙈",
            "🐴", "🐴",
            "🐔", "🐔",
            "🐭", "🐭",
            "🐬", "🐬",
            "🐶", "🐶",
            "🐲", "🐲",
            "🐧", "🐧",
            "🐛", "🐛",
        };
        foreach (var textBlock in mainGrid.Children.OfType<TextBlock>()) {
            if (textBlock.Name != "timerText") {
                textBlock.Visibility = Visibility.Visible;
                int index = random.Next(animalEmoji.Count);
                string nextEmoji = animalEmoji[index];
                textBlock.Text = nextEmoji;
                animalEmoji.RemoveAt(index);
            }
        }
        _timer.Start();
        _tenthOfSecond = 0;
        _matchesFound = 0;
    }

    private void TextBlock(object sender, MouseButtonEventArgs e) {
        TextBlock? textBlock = sender as TextBlock;
        if(_findinMatch == false) {
            textBlock.Visibility = Visibility.Hidden;
            _lastTextBlockClicked = textBlock;
            _findinMatch = true;
        } else if(textBlock.Text == _lastTextBlockClicked.Text) {
            _matchesFound++;
            textBlock.Visibility = Visibility.Hidden;
            _findinMatch = false;
        }
        else {
            _lastTextBlockClicked.Visibility = Visibility.Visible;
            _findinMatch = false;
        }
    }

    private void Timer_Click(object sender, MouseButtonEventArgs e) {
        if(_matchesFound == _TotalPairs) {
            SetUpGame();
        }
    }

    private void InitializeTimer(object sender, MouseButtonEventArgs e) {
        _timer.Interval = TimeSpan.FromSeconds(.1);
        _timer.Tick += Timer_Tick;
    }
}