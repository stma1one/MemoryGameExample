using MemoryGameExample.Models;

namespace MemoryGameExample.Game
{
    /// <summary>
    /// מנוע המשחק: אחראי על יצירת חפיסת הקלפים, ערבוב אקראי, בדיקת התאמה ובדיקת ניצחון.
    /// המחלקה אינה תלויה בפקדי מסך של MAUI ולכן קלה לבדיקה באמצעות בדיקות יחידה.
    /// </summary>
    public class MemoryGameEngine
    {
        /// <summary>
        /// מספר הזוגות בלוח 4×4 (8 זוגות = 16 קלפים).
        /// </summary>
        public const int PairCount = 8;

        /// <summary>
        /// שם תמונת הגב של הקלפים (MAUI ממיר את card_back.svg ל-card_back.png).
        /// </summary>
        public const string CardBackImage = "card_back.png";

        private readonly Random _random;

        /// <summary>
        /// רשימת הקלפים הנוכחית על הלוח לפי הסדר המעורבב.
        /// </summary>
        public List<MemoryCard> Cards { get; private set; }

        /// <summary>
        /// יוצר מנוע משחק חדש. ניתן להעביר Random קבוע בבדיקות כדי לקבל תוצאות צפויות.
        /// </summary>
        public MemoryGameEngine(Random? random = null)
        {
            _random = random ?? new Random();
            Cards = new List<MemoryCard>();
        }

        /// <summary>
        /// מאתחל משחק חדש: יוצר 8 זוגות (16 קלפים) ומערבב אותם בסדר אקראי.
        /// </summary>
        public void StartNewGame()
        {
            Cards = new List<MemoryCard>();
            int nextId = 1;

            for (int pairId = 1; pairId <= PairCount; pairId++)
            {
                string imageName = $"card_{pairId}.png";

                // יוצרים שני קלפים עם אותו PairId ואותה תמונה, אך עם Id ייחודי שונה
                MemoryCard firstCard = new MemoryCard(nextId, pairId, imageName);
                nextId++;

                MemoryCard secondCard = new MemoryCard(nextId, pairId, imageName);
                nextId++;

                Cards.Add(firstCard);
                Cards.Add(secondCard);
            }

            ShuffleCards();
        }

        /// <summary>
        /// מערבב את רשימת הקלפים במקום באמצעות אלגוריתם Fisher-Yates.
        /// </summary>
        private void ShuffleCards()
        {
            for (int i = Cards.Count - 1; i > 0; i--)
            {
                int randomIndex = _random.Next(i + 1);

                // החלפת מיקום בין שני קלפים בעזרת משתנה עזר
                MemoryCard temp = Cards[i];
                Cards[i] = Cards[randomIndex];
                Cards[randomIndex] = temp;
            }
        }

        /// <summary>
        /// בודק אם שני קלפים מהווים זוג תואם (אותו PairId אך לא אותו קלף פיזי).
        /// </summary>
        public bool IsMatch(MemoryCard firstCard, MemoryCard secondCard)
        {
            // הגנה מפני לחיצה כפולה על אותו קלף עצמו
            if (firstCard.Id == secondCard.Id)
            {
                return false;
            }

            return firstCard.PairId == secondCard.PairId;
        }

        /// <summary>
        /// מסמן זוג קלפים כמותאם וכפתוח כדי שיישארו גלויים עד סוף המשחק.
        /// </summary>
        public void MarkAsMatched(MemoryCard firstCard, MemoryCard secondCard)
        {
            firstCard.IsMatched = true;
            firstCard.IsFlipped = true;
            secondCard.IsMatched = true;
            secondCard.IsFlipped = true;
        }

        /// <summary>
        /// מחזיר true רק אם החפיסה אינה ריקה וכל הקלפים כבר נמצאו בזוגות.
        /// </summary>
        public bool AreAllCardsMatched()
        {
            if (Cards.Count == 0)
            {
                return false;
            }

            foreach (MemoryCard card in Cards)
            {
                if (!card.IsMatched)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
