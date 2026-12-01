using MemoryGameExample.Game;
using MemoryGameExample.Models;
using Xunit;

namespace MemoryGameExample.Tests
{
    public class MemoryGameEngineTests
    {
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

        [Fact]
        public void IsMatch_WhenSamePairDifferentCards_ReturnsTrue()
        {
            MemoryGameEngine engine = new MemoryGameEngine();
            MemoryCard cardA = new MemoryCard(1, 3, "card_3.png");
            MemoryCard cardB = new MemoryCard(2, 3, "card_3.png");

            bool result = engine.IsMatch(cardA, cardB);

            Assert.True(result);
        }

        [Fact]
        public void IsMatch_WhenDifferentPairs_ReturnsFalse()
        {
            MemoryGameEngine engine = new MemoryGameEngine();
            MemoryCard cardA = new MemoryCard(1, 3, "card_3.png");
            MemoryCard cardB = new MemoryCard(3, 4, "card_4.png");

            bool result = engine.IsMatch(cardA, cardB);

            Assert.False(result);
        }

        [Fact]
        public void IsMatch_WhenSameCardClickedTwice_ReturnsFalse()
        {
            MemoryGameEngine engine = new MemoryGameEngine();
            MemoryCard cardA = new MemoryCard(1, 3, "card_3.png");

            bool result = engine.IsMatch(cardA, cardA);

            Assert.False(result);
        }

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

