namespace EloRankingSystem.Models
{
    /// <summary>
    /// Application-wide settings
    /// </summary>
    public class ProgramSettings
    {
        public string Theme { get; set; } = "Dark";
        public string? GoogleApiKey { get; set; }
        public string? GoogleCxId { get; set; }
        public double WindowWidth { get; set; } = 1200;
        public double WindowHeight { get; set; } = 800;
        public bool WindowMaximized { get; set; } = false;
    }
}
