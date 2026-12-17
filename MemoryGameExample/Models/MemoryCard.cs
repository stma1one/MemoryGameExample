namespace MemoryGameExample.Models
{
    /// <summary>
    /// מייצגת קלף אחד במשחק הזיכרון ושומרת את הנתונים והמצב הנוכחי שלו.
    /// </summary>
    public class MemoryCard
    {
        /// <summary>
        /// מזהה ייחודי לקלף הבודד (1 עד 16), מאפשר להבדיל בין שני הקלפים של אותו זוג.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// מזהה הזוג (1 עד 8). לשני קלפים תואמים יש את אותו PairId.
        /// </summary>
        public int PairId { get; set; }

        /// <summary>
        /// שם קובץ התמונה המוצגת כשהקלף פתוח (למשל "card_1.png").
        /// </summary>
        public string ImageFileName { get; set; }

        /// <summary>
        /// האם הקלף הפוך כרגע עם הפנים כלפי מעלה.
        /// </summary>
        public bool IsFlipped { get; set; }

        /// <summary>
        /// האם כבר נמצא זוג תואם לקלף זה (קלף מותאם נשאר פתוח עד סוף המשחק).
        /// </summary>
        public bool IsMatched { get; set; }

        /// <summary>
        /// יוצר קלף חדש במצב התחלתי: סגור וטרם הותאם.
        /// </summary>
        public MemoryCard(int id, int pairId, string imageFileName)
        {
            Id = id;
            PairId = pairId;
            ImageFileName = imageFileName;
            IsFlipped = false;
            IsMatched = false;
        }

        /// <summary>
        /// מחזירה את שם קובץ התמונה שצריך להציג כרגע:
        /// את תמונת הקלף אם הוא פתוח או כבר נמצא לו זוג,
        /// ואחרת את תמונת הגב.
        /// </summary>
        public string GetCurrentImage(string cardBackImage)
        {
            if (IsFlipped || IsMatched)
            {
                return ImageFileName;
            }

            return cardBackImage;
        }

        /// <summary>
        /// סוגרת קלף פתוח, אך אינה משנה קלף שכבר סומן כמותאם.
        /// </summary>
        public void Close()
        {
            if (!IsMatched)
            {
                IsFlipped = false;
            }
        }

        /// <summary>
        /// מאפסת את הקלף למצב ההתחלתי של משחק חדש.
        /// </summary>
        public void Reset()
        {
            IsFlipped = false;
            IsMatched = false;
        }
    }
}
