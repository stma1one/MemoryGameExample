using MemoryGameExample.Game;
using MemoryGameExample.Models;
using Xunit;

namespace MemoryGameExample.Tests
{
    /// <summary>
    /// בדיקות יחידה למנוע המשחק MemoryGameEngine (ללא תלות במסך MAUI).
    /// </summary>
    public class MemoryGameEngineTests
    {
        /// <summary>
        /// מוודא שמשחק חדש יוצר בדיוק 16 קלפים המסודרים ב-8 זוגות (2 קלפים לכל PairId).
        /// </summary>
        [Fact]
        public void StartNewGame_CreatesSixteenCardsInEightPairs()
        {
            MemoryGameEngine engine = new MemoryGameEngine(new Random(42));

            engine.StartNewGame();

            Assert.Equal(16, engine.Cards.Count);

            for (int pairId = 1; pairId <= 8; pairId++)
            {
                int countForPair = 0;
                foreach (MemoryCard card in engine.Cards)
                {
                    if (card.PairId == pairId)
                    {
                        countForPair++;
                    }
                }

                Assert.Equal(2, countForPair);
            }
        }

        /// <summary>
        /// מוודא שבתחילת המשחק כל הקלפים סגורים וטרם הותאמו.
        /// </summary>
        [Fact]
        public void StartNewGame_AllCardsStartFaceDownAndUnmatched()
        {
            MemoryGameEngine engine = new MemoryGameEngine(new Random(42));

            engine.StartNewGame();

            foreach (MemoryCard card in engine.Cards)
            {
                Assert.False(card.IsFlipped);
                Assert.False(card.IsMatched);
            }
        }

        /// <summary>
        /// מוודא ששני קלפים שונים עם אותו PairId מזוהים כזוג תואם.
        /// </summary>
        [Fact]
        public void IsMatch_WhenSamePairDifferentCards_ReturnsTrue()
        {
            MemoryGameEngine engine = new MemoryGameEngine();
            MemoryCard cardA = new MemoryCard(1, 3, "card_3.png");
            MemoryCard cardB = new MemoryCard(2, 3, "card_3.png");

            bool result = engine.IsMatch(cardA, cardB);

            Assert.True(result);
        }

        /// <summary>
        /// מוודא ששני קלפים עם PairId שונה אינם מזוהים כזוג תואם.
        /// </summary>
        [Fact]
        public void IsMatch_WhenDifferentPairs_ReturnsFalse()
        {
            MemoryGameEngine engine = new MemoryGameEngine();
            MemoryCard cardA = new MemoryCard(1, 3, "card_3.png");
            MemoryCard cardB = new MemoryCard(3, 4, "card_4.png");

            bool result = engine.IsMatch(cardA, cardB);

            Assert.False(result);
        }

        /// <summary>
        /// מוודא שלחיצה כפולה על אותו קלף עצמו לא תיחשב כהתאמה.
        /// </summary>
        [Fact]
        public void IsMatch_WhenSameCardClickedTwice_ReturnsFalse()
        {
            MemoryGameEngine engine = new MemoryGameEngine();
            MemoryCard cardA = new MemoryCard(1, 3, "card_3.png");

            bool result = engine.IsMatch(cardA, cardA);

            Assert.False(result);
        }

        /// <summary>
        /// מוודא ש-AreAllCardsMatched מחזיר true רק כאשר כל 16 הקלפים סומנו כמותאמים.
        /// </summary>
        [Fact]
        public void AreAllCardsMatched_WhenAllMarkedMatched_ReturnsTrue()
        {
            MemoryGameEngine engine = new MemoryGameEngine(new Random(42));
            engine.StartNewGame();

            Assert.False(engine.AreAllCardsMatched());

            foreach (MemoryCard card in engine.Cards)
            {
                card.IsMatched = true;
            }

            Assert.True(engine.AreAllCardsMatched());
        }
    }
}
