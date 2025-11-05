using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using CsvHelper;
using CsvHelper.Configuration;
using EloRankingSystem.Models;
using System.Globalization;

namespace EloRankingSystem.Managers
{
    /// <summary>
    /// Manages dataset configurations and files
    /// </summary>
    public class DatasetManager
    {
        private const string BASE_CONFIG_DIR = "Datasets";
        public DatasetSettings CurrentSettings { get; private set; }
        public string? CurrentDatasetName { get; private set; }
        public string? CurrentDatasetPath { get; private set; }

        public DatasetManager()
        {
            CurrentSettings = new DatasetSettings();

            // Create base Datasets directory if it doesn't exist
            if (!Directory.Exists(BASE_CONFIG_DIR))
            {
                Directory.CreateDirectory(BASE_CONFIG_DIR);
                Console.WriteLine($"Created Datasets directory: {BASE_CONFIG_DIR}");
            }
        }

        public List<string> GetAvailableDatasets()
        {
            if (!Directory.Exists(BASE_CONFIG_DIR))
                return new List<string>();

            return Directory.GetDirectories(BASE_CONFIG_DIR)
                .Select(Path.GetFileName)
                .Where(name => !string.IsNullOrEmpty(name))
                .Cast<string>()
                .ToList();
        }

        public bool CreateDataset(string datasetName, string? csvFile = null)
        {
            try
            {
                string datasetPath = Path.Combine(BASE_CONFIG_DIR, datasetName);

                // Check if dataset already exists
                if (Directory.Exists(datasetPath))
                {
                    Console.WriteLine($"Dataset '{datasetName}' already exists");
                    return false;
                }

                // Create dataset directory
                Directory.CreateDirectory(datasetPath);

                // Create image cache directory
                string imageCachePath = Path.Combine(datasetPath, "ImageCache");
                Directory.CreateDirectory(imageCachePath);

                // Determine CSV file path
                string csvPath;
                if (!string.IsNullOrEmpty(csvFile) && File.Exists(csvFile))
                {
                    // Copy external CSV to the dataset directory
                    csvPath = Path.Combine(datasetPath, $"{datasetName}.csv");
                    File.Copy(csvFile, csvPath);
                }
                else
                {
                    // Create initial CSV file with headers
                    csvPath = Path.Combine(datasetPath, $"{datasetName}.csv");
                    using var writer = new StreamWriter(csvPath, false, Encoding.UTF8);
                    using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

                    csv.WriteField("Name");
                    csv.WriteField("Rank");
                    csv.WriteField("Score (1-10)");
                    csv.WriteField("Elo Rating");
                    csv.WriteField("Matches Played");
                    csv.WriteField("Wins");
                    csv.WriteField("Losses");
                    csv.WriteField("Draws");
                    csv.WriteField("Rating Deviation");
                    csv.NextRecord();
                }

                // Create and save settings
                var settings = new DatasetSettings
                {
                    CsvFile = Path.GetFileName(csvPath),
                    Keyword = datasetName,
                    TargetMatches = null
                };

                string settingsPath = Path.Combine(datasetPath, $"{datasetName}_settings.json");
                SaveSettings(settingsPath, settings);

                Console.WriteLine($"Created dataset: {datasetName}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating dataset: {ex.Message}");
                return false;
            }
        }

        public bool DeleteDataset(string datasetName)
        {
            try
            {
                string datasetPath = Path.Combine(BASE_CONFIG_DIR, datasetName);

                if (!Directory.Exists(datasetPath))
                {
                    Console.WriteLine($"Dataset '{datasetName}' not found");
                    return false;
                }

                Directory.Delete(datasetPath, true);
                Console.WriteLine($"Deleted dataset: {datasetName}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting dataset: {ex.Message}");
                return false;
            }
        }

        public bool LoadDataset(string datasetName)
        {
            try
            {
                string datasetPath = Path.Combine(BASE_CONFIG_DIR, datasetName);

                if (!Directory.Exists(datasetPath))
                {
                    Console.WriteLine($"Dataset '{datasetName}' not found");
                    return false;
                }

                string settingsPath = Path.Combine(datasetPath, $"{datasetName}_settings.json");

                if (File.Exists(settingsPath))
                {
                    // Load from settings file
                    string json = File.ReadAllText(settingsPath, Encoding.UTF8);
                    CurrentSettings = JsonSerializer.Deserialize<DatasetSettings>(json) ?? new DatasetSettings();
                }
                else
                {
                    // No settings file - intelligently find CSV file
                    string csvFile = FindCsvFile(datasetPath, datasetName);
                    
                    if (string.IsNullOrEmpty(csvFile))
                    {
                        Console.WriteLine($"No CSV file found in dataset '{datasetName}'");
                        return false;
                    }

                    CurrentSettings = new DatasetSettings
                    {
                        CsvFile = Path.GetFileName(csvFile),
                        Keyword = datasetName
                    };
                }

                CurrentDatasetName = datasetName;
                CurrentDatasetPath = datasetPath;

                Console.WriteLine($"Loaded dataset: {datasetName}");
                Console.WriteLine($"CSV file: {CurrentSettings.CsvFile}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading dataset: {ex.Message}");
                return false;
            }
        }

        private string FindCsvFile(string datasetPath, string datasetName)
        {
            // Priority 1: Exact match with dataset name
            string exactMatch = Path.Combine(datasetPath, $"{datasetName}.csv");
            if (File.Exists(exactMatch))
            {
                Console.WriteLine($"Found CSV: {Path.GetFileName(exactMatch)} (exact match)");
                return exactMatch;
            }

            // Priority 2: Any CSV file in the directory (excluding settings backups)
            var csvFiles = Directory.GetFiles(datasetPath, "*.csv")
                .Where(f => !f.EndsWith("_backup.csv", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (csvFiles.Count == 1)
            {
                Console.WriteLine($"Found CSV: {Path.GetFileName(csvFiles[0])} (only CSV file)");
                return csvFiles[0];
            }

            if (csvFiles.Count > 1)
            {
                // Multiple CSV files - prefer one matching dataset name (case-insensitive)
                var matchingFile = csvFiles.FirstOrDefault(f => 
                    Path.GetFileNameWithoutExtension(f).Equals(datasetName, StringComparison.OrdinalIgnoreCase));
                
                if (matchingFile != null)
                {
                    Console.WriteLine($"Found CSV: {Path.GetFileName(matchingFile)} (name match)");
                    return matchingFile;
                }

                // Otherwise use the first one
                Console.WriteLine($"Found CSV: {Path.GetFileName(csvFiles[0])} (first of {csvFiles.Count})");
                Console.WriteLine($"Note: Multiple CSV files found. Using: {Path.GetFileName(csvFiles[0])}");
                return csvFiles[0];
            }

            // Priority 3: Legacy default name
            string legacyFile = Path.Combine(datasetPath, "list.csv");
            if (File.Exists(legacyFile))
            {
                Console.WriteLine($"Found CSV: list.csv (legacy default)");
                return legacyFile;
            }

            return string.Empty;
        }

        public void SaveCurrentSettings()
        {
            if (string.IsNullOrEmpty(CurrentDatasetName) || string.IsNullOrEmpty(CurrentDatasetPath))
                return;

            try
            {
                string settingsPath = Path.Combine(CurrentDatasetPath, $"{CurrentDatasetName}_settings.json");
                SaveSettings(settingsPath, CurrentSettings);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        private void SaveSettings(string path, DatasetSettings settings)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(settings, options);
            File.WriteAllText(path, json, Encoding.UTF8);
        }

        public string GetCsvPath()
        {
            if (string.IsNullOrEmpty(CurrentDatasetPath) || string.IsNullOrEmpty(CurrentSettings.CsvFile))
                return string.Empty;

            string csvPath = Path.Combine(CurrentDatasetPath, CurrentSettings.CsvFile);
            
            // Verify the file exists
            if (!File.Exists(csvPath))
            {
                Console.WriteLine($"Warning: CSV file not found: {csvPath}");
                Console.WriteLine($"Looking for alternative CSV files in: {CurrentDatasetPath}");
                
                // Try to find any CSV file as a fallback
                string? fallbackCsv = FindCsvFile(CurrentDatasetPath, CurrentDatasetName ?? "");
                if (!string.IsNullOrEmpty(fallbackCsv))
                {
                    Console.WriteLine($"Using alternative CSV: {Path.GetFileName(fallbackCsv)}");
                    CurrentSettings.CsvFile = Path.GetFileName(fallbackCsv);
                    return fallbackCsv;
                }
            }

            return csvPath;
        }

        public string GetImageCachePath()
        {
            if (string.IsNullOrEmpty(CurrentDatasetPath))
                return string.Empty;

            return Path.Combine(CurrentDatasetPath, "ImageCache");
        }
    }
}
