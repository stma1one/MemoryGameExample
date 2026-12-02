using System.Diagnostics;
using MemoryGameExample.Game;
using MemoryGameExample.Models;

namespace MemoryGameExample
{
    /// <summary>
    /// הדף הראשי של משחק הזיכרון (שלב 4): מנהל את לוח 4×4, אנימציות ההיפוך,
    /// בדיקת זוגות, המתנה באי-התאמה עם נעילת לחיצות והודעת סיום.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private readonly MemoryGameEngine _engine = new MemoryGameEngine();

        // מילון שמקשר כל כפתור על המסך לאובייקט הקלף המתאים לו במנוע המשחק
        private readonly Dictionary<ImageButton, MemoryCard> _cardLookup = new Dictionary<ImageButton, MemoryCard>();

        // משתני מצב התור הנוכחי: הקלף הראשון שנפתח ודגל נעילה בזמן המתנה
        private ImageButton? _firstButton;
        private MemoryCard? _firstCard;
        private bool _isWaitingForMismatch;

        /// <summary>
        /// מאתחל את הדף ומתחיל משחק חדש עם לוח מעורבב.
        /// </summary>
        public MainPage()
        {
            InitializeComponent();
            StartNewGame();
        }

        /// <summary>
        /// מאפס את מצב התור, מערבב חפיסה חדשה במנוע ובונה מחדש את 16 הקלפים על הלוח.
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
        /// מנהל תור שלם בעת לחיצה על קלף: פתיחת קלף ראשון/שני, בדיקת התאמה, השהיה והודעת ניצחון.
        /// עטוף ב-try-catch-finally כי מדובר באירוע async void — כך שגיאה לא צפויה לא תקריס
        /// את האפליקציה ודגל הנעילה _isWaitingForMismatch תמיד ישתחרר.
        /// </summary>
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

            if (!_cardLookup.TryGetValue(clickedButton, out MemoryCard? clickedCard))
            {
                return;
            }

            if (clickedCard.IsFlipped || clickedCard.IsMatched)
            {
                return;
            }

            bool isSecondCard = _firstCard != null && _firstButton != null;
            if (isSecondCard)
            {
                // נועלים לחיצות נוספות עד לסיום בדיקת הזוג (והמתנה במקרה של אי-התאמה)
                _isWaitingForMismatch = true;
            }

            try
            {
                clickedCard.IsFlipped = true;
                await FlipCardAsync(clickedButton, clickedCard.ImageFileName);

                if (!isSecondCard)
                {
                    _firstCard = clickedCard;
                    _firstButton = clickedButton;
                    return;
                }

                if (_engine.IsMatch(_firstCard!, clickedCard))
                {
                    _engine.MarkAsMatched(_firstCard!, clickedCard);
                    _firstCard = null;
                    _firstButton = null;

                    if (_engine.AreAllCardsMatched())
                    {
                        await DisplayAlertAsync("כל הכבוד!", "מצאתם את כל 8 הזוגות!", "אישור");
                    }

                    return;
                }

                // אין התאמה: ממתינים 800ms כדי שהשחקן יזכור את הקלפים, ואז הופכים את שניהם חזרה לגב
                await Task.Delay(800);

                _firstCard!.IsFlipped = false;
                clickedCard.IsFlipped = false;

                await Task.WhenAll(
                    FlipCardAsync(_firstButton!, MemoryGameEngine.CardBackImage),
                    FlipCardAsync(clickedButton, MemoryGameEngine.CardBackImage));

                _firstCard = null;
                _firstButton = null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error handling card click: {ex.Message}");
                _firstCard = null;
                _firstButton = null;
            }
            finally
            {
                // מבטיח שהלוח לעולם לא יישאר נעול לצמיתות גם במקרה של חריגה
                if (isSecondCard)
                {
                    _isWaitingForMismatch = false;
                }
            }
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
        /// מאפס את המשחק ובונה לוח חדש בעת לחיצה על "התחל מחדש" (לא באמצע המתנה לאי-התאמה).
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
