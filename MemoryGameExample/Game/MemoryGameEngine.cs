using MemoryGameExample.Models;

namespace MemoryGameExample.Game
{
    public class MemoryGameEngine
    {
        public const int PairCount = 8;
        public const string CardBackImage = "card_back.png";

        private readonly Random _random;

        public List<MemoryCard> Cards { get; private set; }

        public MemoryGameEngine(Random? random = null)
        {
            _random = random ?? new Random();
            Cards = new List<MemoryCard>();
        }

        public void StartNewGame()
        {
            Cards = new List<MemoryCard>();
            int nextId = 1;

            for (int pairId = 1; pairId <= PairCount; pairId++)
            {
                string imageName = $"card_{pairId}.png";

                MemoryCard firstCard = new MemoryCard(nextId, pairId, imageName);
                nextId++;

                MemoryCard secondCard = new MemoryCard(nextId, pairId, imageName);
                nextId++;

                Cards.Add(firstCard);
                Cards.Add(secondCard);
            }

            ShuffleCards();
        }

        private void ShuffleCards()
        {
            for (int i = Cards.Count - 1; i > 0; i--)
            {
                int randomIndex = _random.Next(i + 1);

                MemoryCard temp = Cards[i];
                Cards[i] = Cards[randomIndex];
                Cards[randomIndex] = temp;
            }
        }

        public bool IsMatch(MemoryCard firstCard, MemoryCard secondCard)
        {
            if (firstCard.Id == secondCard.Id)
            {
                return false;
            }

            return firstCard.PairId == secondCard.PairId;
        }

        public void MarkAsMatched(MemoryCard firstCard, MemoryCard secondCard)
        {
            firstCard.IsMatched = true;
            firstCard.IsFlipped = true;
            secondCard.IsMatched = true;
            secondCard.IsFlipped = true;
        }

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

