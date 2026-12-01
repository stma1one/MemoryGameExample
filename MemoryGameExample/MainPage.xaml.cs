using MemoryGameExample.Game;
using MemoryGameExample.Models;

namespace MemoryGameExample
{
    public partial class MainPage : ContentPage
    {
        private readonly MemoryGameEngine _engine = new MemoryGameEngine();
        private readonly Dictionary<ImageButton, MemoryCard> _cardLookup = new Dictionary<ImageButton, MemoryCard>();

        private ImageButton? _firstButton;
        private MemoryCard? _firstCard;
        private bool _isWaitingForMismatch;

        public MainPage()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            _firstButton = null;
            _firstCard = null;
            _isWaitingForMismatch = false;

            _engine.StartNewGame();
            BuildBoard();
        }

        private void BuildBoard()
        {
            BoardGrid.Children.Clear();
            _cardLookup.Clear();

            for (int index = 0; index < _engine.Cards.Count; index++)
            {
                MemoryCard card = _engine.Cards[index];

                ImageButton cardButton = new ImageButton
                {
                    Source = MemoryGameEngine.CardBackImage,
                    Aspect = Aspect.AspectFit,
                    BackgroundColor = Colors.Transparent,
                    CornerRadius = 14,
                    Padding = 2
                };

                cardButton.Clicked += OnCardClicked;
                _cardLookup[cardButton] = card;

                int row = index / 4;
                int column = index % 4;
                BoardGrid.Add(cardButton, column, row);
            }
        }

        private async void OnCardClicked(object? sender, EventArgs e)
        {
            if (_isWaitingForMismatch)
            {
                return;
            }

            if (sender is not ImageButton clickedButton)
            {
                return;
            }

            MemoryCard clickedCard = _cardLookup[clickedButton];

            if (clickedCard.IsFlipped || clickedCard.IsMatched)
            {
                return;
            }

            clickedCard.IsFlipped = true;
            await FlipCardAsync(clickedButton, clickedCard.ImageFileName);

            if (_firstCard == null || _firstButton == null)
            {
                _firstCard = clickedCard;
                _firstButton = clickedButton;
                return;
            }

            _isWaitingForMismatch = true;

            if (_engine.IsMatch(_firstCard, clickedCard))
            {
                _engine.MarkAsMatched(_firstCard, clickedCard);
                _firstCard = null;
                _firstButton = null;
                _isWaitingForMismatch = false;

                if (_engine.AreAllCardsMatched())
                {
                    await DisplayAlertAsync("כל הכבוד!", "מצאתם את כל 8 הזוגות!", "אישור");
                }

                return;
            }

            await Task.Delay(800);

            _firstCard.IsFlipped = false;
            clickedCard.IsFlipped = false;

            await Task.WhenAll(
                FlipCardAsync(_firstButton, MemoryGameEngine.CardBackImage),
                FlipCardAsync(clickedButton, MemoryGameEngine.CardBackImage));

            _firstCard = null;
            _firstButton = null;
            _isWaitingForMismatch = false;
        }

        private async Task FlipCardAsync(ImageButton cardButton, string newImageSource)
        {
            await cardButton.RotateYToAsync(90, 120);
            cardButton.Source = newImageSource;
            await cardButton.RotateYToAsync(0, 120);
        }

        private void OnRestartClicked(object? sender, EventArgs e)
        {
            if (_isWaitingForMismatch)
            {
                return;
            }

            StartNewGame();
        }
    }
}
