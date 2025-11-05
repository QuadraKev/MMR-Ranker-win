namespace EloRankingSystem.Models
{
    /// <summary>
    /// Settings for a specific dataset
    /// </summary>
    public class DatasetSettings
    {
        public string CsvFile { get; set; } = "list.csv";
        public int? TargetMatches { get; set; } = null; // null means auto-calculate
        public string Keyword { get; set; } = "item";
        public string? GoogleApiKey { get; set; }
        public string? GoogleCxId { get; set; }
    }
}
