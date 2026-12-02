using System.Diagnostics;
using MemoryGameExample.Game;
using MemoryGameExample.Models;

namespace MemoryGameExample
{
    /// <summary>
    /// הדף הראשי של משחק הזיכרון (שלב 3): מציג את לוח 4×4 ומטפל באנימציית היפוך קלף בלחיצה.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private readonly MemoryGameEngine _engine = new MemoryGameEngine();

        // מילון שמקשר כל כפתור על המסך לאובייקט הקלף המתאים לו במנוע המשחק
        private readonly Dictionary<ImageButton, MemoryCard> _cardLookup = new Dictionary<ImageButton, MemoryCard>();

        private ImageButton? _firstButton;
        private MemoryCard? _firstCard;
        private bool _isWaitingForMismatch;

        public MainPage()
        {
            InitializeComponent();
            StartNewGame();
        }

        /// <summary>
        /// מערבב חפיסה חדשה במנוע ובונה מחדש את 16 הקלפים על הלוח.
        /// </summary>
        private void StartNewGame()
        {
            _firstButton = null;
            _firstCard = null;
            _isWaitingForMismatch = false;

            _engine.StartNewGame();
            BuildBoard();
        }

        /// <summary>
        /// יוצר דינמית 16 כפתורי ImageButton בלוח 4×4 ומציג על כולם את תמונת הגב.
        /// </summary>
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

                // המרת אינדקס חד-ממדי (0..15) למיקום שורה ועמודה בלוח 4×4
                int row = index / 4;
                int column = index % 4;
                BoardGrid.Add(cardButton, column, row);
            }
        }

        /// <summary>
        /// מופעל בעת לחיצה על קלף. מכיוון שזהו אירוע async void, עוטפים ב-try-catch
        /// כדי ששגיאת אנימציה לא צפויה לא תקריס את האפליקציה.
        /// </summary>
        private async void OnCardClicked(object? sender, EventArgs e)
        {
            if (_isWaitingForMismatch)
            {
                return;
            }

            if (sender is not ImageButton clickedButton)
            {
                if (sender is not ImageButton clickedButton)
                {
                    return;
                }

                if (!_cardLookup.TryGetValue(clickedButton, out MemoryCard? clickedCard))
                {
                    return;
                }

                if (clickedCard.IsFlipped)
                {
                    return;
                }

                clickedCard.IsFlipped = true;
                await FlipCardAsync(clickedButton, clickedCard.ImageFileName);
            }

            MemoryCard clickedCard = _cardLookup[clickedButton];

            if (clickedCard.IsFlipped || clickedCard.IsMatched)
            {
                Debug.WriteLine($"Error flipping card: {ex.Message}");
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

        /// <summary>
        /// מבצע אנימציית היפוך קלף: מסובב ל-90 מעלות, מחליף תמונה כשהקלף על הצד, ומסובב חזרה ל-0.
        /// </summary>
        private async Task FlipCardAsync(ImageButton cardButton, string newImageSource)
        {
            await cardButton.RotateYToAsync(90, 120);
            cardButton.Source = newImageSource;
            await cardButton.RotateYToAsync(0, 120);
        }

        /// <summary>
        /// מאפס את המשחק ובונה לוח חדש בעת לחיצה על כפתור "התחל מחדש".
        /// </summary>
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
