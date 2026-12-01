using MemoryGameExample.Game;
using MemoryGameExample.Models;

namespace MemoryGameExample
{
    public partial class MainPage : ContentPage
    {
        private readonly MemoryGameEngine _engine = new MemoryGameEngine();
        private readonly Dictionary<ImageButton, MemoryCard> _cardLookup = new Dictionary<ImageButton, MemoryCard>();

        public MainPage()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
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
            if (sender is not ImageButton clickedButton)
            {
                return;
            }

            MemoryCard clickedCard = _cardLookup[clickedButton];

            if (clickedCard.IsFlipped)
            {
                return;
            }

            clickedCard.IsFlipped = true;
            await FlipCardAsync(clickedButton, clickedCard.ImageFileName);
        }

        private async Task FlipCardAsync(ImageButton cardButton, string newImageSource)
        {
            await cardButton.RotateYToAsync(90, 120);
            cardButton.Source = newImageSource;
            await cardButton.RotateYToAsync(0, 120);
        }

        private void OnRestartClicked(object? sender, EventArgs e)
        {
            StartNewGame();
        }
    }
}
