using System;
using System.IO;
using System.Text;
using System.Text.Json;
using EloRankingSystem.Models;

namespace EloRankingSystem.Managers
{
    /// <summary>
    /// Manages application-wide program settings
    /// </summary>
    public class SettingsManager
    {
        private const string SETTINGS_FILE = "program_settings.json";
        public ProgramSettings Settings { get; private set; }

        public SettingsManager()
        {
            Settings = LoadSettings();
        }

        private ProgramSettings LoadSettings()
        {
            try
            {
                if (File.Exists(SETTINGS_FILE))
                {
                    string json = File.ReadAllText(SETTINGS_FILE, Encoding.UTF8);
                    return JsonSerializer.Deserialize<ProgramSettings>(json) ?? new ProgramSettings();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading settings: {ex.Message}");
            }

            return new ProgramSettings();
        }

        public void SaveSettings()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(Settings, options);
                File.WriteAllText(SETTINGS_FILE, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
            }
        }
    }
}
