namespace MemoryGameExample.Models
{
    public class MemoryCard
    {
        public int Id { get; set; }
        public int PairId { get; set; }
        public string ImageFileName { get; set; }
        public bool IsFlipped { get; set; }
        public bool IsMatched { get; set; }

        public MemoryCard(int id, int pairId, string imageFileName)
        {
            Id = id;
            PairId = pairId;
            ImageFileName = imageFileName;
            IsFlipped = false;
            IsMatched = false;
        }
    }
}

