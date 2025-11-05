namespace EloRankingSystem.Models
{
    /// <summary>
    /// Represents a ranked item with Elo rating and statistics
    /// </summary>
    public class EloData
    {
        public string Name { get; set; } = string.Empty;
        public double Rating { get; set; }
        public int Matches { get; set; }
        public double NormalizedRating { get; set; }
        public double RatingDeviation { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
        public int Rank { get; set; }

        public EloData()
        {
            Rating = 1300;
            Matches = 0;
            NormalizedRating = 5.5;
            RatingDeviation = 350.0;
            Wins = 0;
            Losses = 0;
            Draws = 0;
            Rank = 0;
        }

        public EloData(string name, double rating = 1300, int matches = 0, double ratingDeviation = 350.0)
        {
            Name = name;
            Rating = rating;
            Matches = matches;
            NormalizedRating = 5.5;
            RatingDeviation = ratingDeviation;
            Wins = 0;
            Losses = 0;
            Draws = 0;
            Rank = 0;
        }

        /// <summary>
        /// Win rate as a percentage
        /// </summary>
        public double WinRate
        {
            get
            {
                if (Matches == 0) return 0;
                return (double)Wins / Matches * 100;
            }
        }

        /// <summary>
        /// Gets the uncertainty level (Low, Medium, High)
        /// </summary>
        public string UncertaintyLevel
        {
            get
            {
                if (RatingDeviation > 150) return "High";
                if (RatingDeviation > 80) return "Medium";
                return "Low";
            }
        }
    }
}
