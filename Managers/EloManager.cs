using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using EloRankingSystem.Models;

namespace EloRankingSystem.Managers
{
    /// <summary>
    /// Fast-Convergence Rating System
    /// Combines elements from Elo and Glicko-2 to achieve accurate ratings within 5 matches
    /// </summary>
    public class EloManager
    {
        private Dictionary<string, EloData> objects = new();
        public string? CsvFile { get; private set; }

        // Constants
        public const double DEFAULT_RATING = 1300;
        public const double MIN_RATING = 100;
        public const double INITIAL_RD = 350.0;
        public const double MIN_RD = 30.0;
        public const double RD_DECAY = 0.6;
        public const double BASE_K_FACTOR = 32;
        public static readonly double[] INITIAL_K_FACTORS = { 600, 450, 350, 275, 220 };

        public EloManager()
        {
        }

        public Dictionary<string, EloData> GetObjects()
        {
            return new Dictionary<string, EloData>(objects);
        }

        public void ClearRankings()
        {
            objects.Clear();
            CsvFile = null;
            Console.WriteLine("All rankings have been cleared.");
        }

        public bool LoadFromCsv(string filename)
        {
            Console.WriteLine($"Looking for file: {filename}");

            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    Encoding = Encoding.UTF8,
                    BadDataFound = null
                };

                using var reader = new StreamReader(filename, Encoding.UTF8);
                using var csv = new CsvReader(reader, config);

                csv.Read();
                csv.ReadHeader();
                var headers = csv.HeaderRecord ?? Array.Empty<string>();

                // Find column indices
                int nameIdx = 0;
                int? ratingIdx = headers.Contains("Elo Rating") ? Array.IndexOf(headers, "Elo Rating") : null;
                int? matchesIdx = headers.Contains("Matches Played") ? Array.IndexOf(headers, "Matches Played") : null;
                int? scoreIdx = headers.Contains("Score (1-10)") ? Array.IndexOf(headers, "Score (1-10)") : null;
                int? rdIdx = headers.Contains("Rating Deviation") ? Array.IndexOf(headers, "Rating Deviation") : null;
                int? winsIdx = headers.Contains("Wins") ? Array.IndexOf(headers, "Wins") : null;
                int? lossesIdx = headers.Contains("Losses") ? Array.IndexOf(headers, "Losses") : null;
                int? drawsIdx = headers.Contains("Draws") ? Array.IndexOf(headers, "Draws") : null;

                int loadedCount = 0;

                while (csv.Read())
                {
                    string name = csv.GetField<string>(nameIdx) ?? "";
                    if (string.IsNullOrWhiteSpace(name)) continue;

                    double? rating = ratingIdx.HasValue && !string.IsNullOrEmpty(csv.GetField(ratingIdx.Value))
                        ? csv.GetField<double>(ratingIdx.Value) : null;
                    int? matches = matchesIdx.HasValue && !string.IsNullOrEmpty(csv.GetField(matchesIdx.Value))
                        ? csv.GetField<int>(matchesIdx.Value) : null;
                    double score = scoreIdx.HasValue && !string.IsNullOrEmpty(csv.GetField(scoreIdx.Value))
                        ? csv.GetField<double>(scoreIdx.Value) : 5.5;
                    double? rd = rdIdx.HasValue && !string.IsNullOrEmpty(csv.GetField(rdIdx.Value))
                        ? csv.GetField<double>(rdIdx.Value) : null;

                    AddObject(name, rating, matches, rd);

                    if (scoreIdx.HasValue)
                        objects[name].NormalizedRating = score;

                    objects[name].Wins = winsIdx.HasValue && !string.IsNullOrEmpty(csv.GetField(winsIdx.Value))
                        ? csv.GetField<int>(winsIdx.Value) : 0;
                    objects[name].Losses = lossesIdx.HasValue && !string.IsNullOrEmpty(csv.GetField(lossesIdx.Value))
                        ? csv.GetField<int>(lossesIdx.Value) : 0;
                    objects[name].Draws = drawsIdx.HasValue && !string.IsNullOrEmpty(csv.GetField(drawsIdx.Value))
                        ? csv.GetField<int>(drawsIdx.Value) : 0;

                    loadedCount++;
                }

                if (loadedCount == 0)
                {
                    Console.WriteLine("No objects found in the CSV file.");
                    return false;
                }

                Console.WriteLine($"Successfully loaded {loadedCount} objects.");
                CsvFile = filename;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading file: {ex.Message}");
                return false;
            }
        }

        public void AddObject(string name, double? rating = null, int? matches = null, double? ratingDeviation = null)
        {
            if (!objects.ContainsKey(name))
            {
                objects[name] = new EloData
                {
                    Name = name,
                    Rating = rating ?? DEFAULT_RATING,
                    Matches = matches ?? 0,
                    NormalizedRating = 5.5,
                    RatingDeviation = ratingDeviation ?? INITIAL_RD,
                    Wins = 0,
                    Losses = 0,
                    Draws = 0
                };
            }
        }

        public double CalculateKFactor(int matches, double ratingDeviation)
        {
            double baseK;

            // Use aggressive K-factors for first 5 matches
            if (matches < INITIAL_K_FACTORS.Length)
            {
                baseK = INITIAL_K_FACTORS[matches];
            }
            else
            {
                baseK = BASE_K_FACTOR;
            }

            // Scale K-factor by rating deviation
            double rdNormalized = (ratingDeviation - MIN_RD) / (INITIAL_RD - MIN_RD);
            rdNormalized = Math.Max(0, Math.Min(1, rdNormalized));
            double rdMultiplier = 0.7 + (rdNormalized * 0.6);

            return baseK * rdMultiplier;
        }

        public double UpdateRatingDeviation(double rd, int matches)
        {
            double newRd;

            if (matches <= 5)
            {
                // Fast convergence: RD drops significantly in first 5 games
                newRd = rd * RD_DECAY;
            }
            else
            {
                // Slower decay after initial convergence
                newRd = rd * 0.95;
            }

            return Math.Max(MIN_RD, newRd);
        }

        public void UpdateRatings(string object1, string object2, double result)
        {
            if (!objects.ContainsKey(object1) || !objects.ContainsKey(object2))
                throw new ArgumentException("Both objects must exist before updating ratings");

            var obj1 = objects[object1];
            var obj2 = objects[object2];

            double r1 = obj1.Rating;
            double r2 = obj2.Rating;
            int matches1 = obj1.Matches;
            int matches2 = obj2.Matches;
            double rd1 = obj1.RatingDeviation;
            double rd2 = obj2.RatingDeviation;

            // Calculate K-factors
            double k1 = CalculateKFactor(matches1, rd1);
            double k2 = CalculateKFactor(matches2, rd2);

            // Calculate expected scores
            double exp1 = 1.0 / (1.0 + Math.Pow(10, (r2 - r1) / 400.0));
            double exp2 = 1.0 - exp1;

            // Calculate rating changes
            double delta1 = k1 * (result - exp1);
            double delta2 = k2 * ((1.0 - result) - exp2);

            double newR1 = r1 + delta1;
            double newR2 = r2 + delta2;

            // Apply minimum rating restriction
            obj1.Rating = Math.Max(MIN_RATING, newR1);
            obj2.Rating = Math.Max(MIN_RATING, newR2);

            // Increment match counts
            obj1.Matches++;
            obj2.Matches++;

            // Update rating deviations
            obj1.RatingDeviation = UpdateRatingDeviation(rd1, obj1.Matches);
            obj2.RatingDeviation = UpdateRatingDeviation(rd2, obj2.Matches);

            // Track match result statistics
            if (result == 1.0)
            {
                obj1.Wins++;
                obj2.Losses++;
            }
            else if (result == 0.0)
            {
                obj1.Losses++;
                obj2.Wins++;
            }
            else // Draw
            {
                obj1.Draws++;
                obj2.Draws++;
            }
        }

        public (string, string) GenerateMatchup(int targetMatches)
        {
            var objectNames = objects.Keys.ToList();

            if (objectNames.Count < 2)
                throw new InvalidOperationException("Need at least 2 objects for matchup");

            var random = new Random();

            // Identify items with high uncertainty
            var uncertainItems = objectNames
                .Where(obj => objects[obj].RatingDeviation > 150)
                .ToList();

            // Identify under-matched items
            var underMatched = objectNames
                .Where(obj => objects[obj].Matches < targetMatches * 0.8)
                .ToList();

            List<string> priorityPool;

            // Priority 1: Items with high uncertainty
            if (uncertainItems.Any())
            {
                priorityPool = uncertainItems;
            }
            // Priority 2: Under-matched items
            else if (underMatched.Any())
            {
                priorityPool = underMatched;
            }
            // Priority 3: Standard rating-based matching
            else
            {
                var sortedByElo = objectNames.OrderBy(x => objects[x].Rating).ToList();
                int n = sortedByElo.Count;
                int idx1 = Math.Clamp((int)(random.NextGaussian() * n / 6 + n / 2), 0, n - 1);
                string obj1 = sortedByElo[idx1];

                int window = Math.Max(2, (int)(n * 0.2));
                int minIdx = Math.Max(0, idx1 - window);
                int maxIdx = Math.Min(n - 1, idx1 + window);

                var windowOptions = sortedByElo.Skip(minIdx).Take(maxIdx - minIdx + 1)
                    .Where(o => o != obj1).ToList();

                string obj2 = windowOptions.Any()
                    ? windowOptions[random.Next(windowOptions.Count)]
                    : objectNames.Where(o => o != obj1).ToList()[random.Next(objectNames.Count - 1)];

                return (obj1, obj2);
            }

            // Select first object from priority pool based on uncertainty score
            priorityPool.Sort((a, b) => UncertaintyScore(b, targetMatches).CompareTo(UncertaintyScore(a, targetMatches)));
            int firstPoolSize = Math.Max(1, priorityPool.Count / 5);
            string firstObj = priorityPool[random.Next(firstPoolSize)];

            // Select second object balancing rating similarity and uncertainty
            var similarRating = objectNames
                .Where(obj => obj != firstObj)
                .Select(obj =>
                {
                    double ratingDiff = Math.Abs(objects[obj].Rating - objects[firstObj].Rating);
                    double uncertaintyBonus = objects[obj].RatingDeviation / INITIAL_RD;
                    double score = (ratingDiff / 400.0) - (uncertaintyBonus * 0.3);
                    return (obj, score);
                })
                .OrderBy(x => x.score)
                .ToList();

            int poolSize = Math.Max(1, similarRating.Count / 3);
            string secondObj = similarRating[random.Next(poolSize)].obj;

            return (firstObj, secondObj);
        }

        private double UncertaintyScore(string obj, int targetMatches)
        {
            double rdScore = objects[obj].RatingDeviation / INITIAL_RD;
            double matchScore = 1.0 - (objects[obj].Matches / (double)Math.Max(targetMatches, 1));
            return rdScore * 0.6 + matchScore * 0.4;
        }

        public int CalculateRequiredMatches()
        {
            int itemCount = objects.Count;

            if (itemCount < 2) return 0;
            if (itemCount <= 10) return 15;
            if (itemCount <= 25) return 20;
            if (itemCount <= 50) return 25;
            if (itemCount <= 100) return 30;
            if (itemCount <= 200) return 35;
            if (itemCount <= 500) return 40;
            return 45;
        }

        public void NormalizeRatings()
        {
            if (objects.Count == 0) return;

            double minRating = objects.Values.Min(o => o.Rating);
            double maxRating = objects.Values.Max(o => o.Rating);

            foreach (var obj in objects.Values)
            {
                if (maxRating > minRating)
                {
                    obj.NormalizedRating = 1.0 + (obj.Rating - minRating) / (maxRating - minRating) * 9.0;
                }
                else
                {
                    obj.NormalizedRating = 5.5;
                }
            }
        }

        public List<EloData> GetRankedList()
        {
            var ranked = objects.Values
                .OrderByDescending(o => o.Rating)
                .ToList();

            for (int i = 0; i < ranked.Count; i++)
            {
                ranked[i].Rank = i + 1;
            }

            return ranked;
        }

        public void UpdateCsvWithRankings(bool normalize = false)
        {
            if (string.IsNullOrEmpty(CsvFile))
            {
                Console.WriteLine("No CSV file loaded");
                return;
            }

            try
            {
                if (normalize)
                {
                    NormalizeRatings();
                }

                var ranked = GetRankedList();

                // Read all original data
                var lines = File.ReadAllLines(CsvFile, Encoding.UTF8).ToList();
                if (lines.Count == 0) return;

                var headers = lines[0].Split(',').ToList();

                // Create header map
                var headerMap = new Dictionary<string, int>();
                for (int i = 0; i < headers.Count; i++)
                {
                    headerMap[headers[i].Trim('"')] = i;
                }

                // Update rows
                for (int i = 1; i < lines.Count; i++)
                {
                    var fields = ParseCsvLine(lines[i]);
                    if (fields.Count == 0 || string.IsNullOrEmpty(fields[0])) continue;

                    string name = fields[0].Trim('"');
                    if (!objects.ContainsKey(name)) continue;

                    var data = objects[name];

                    if (headerMap.ContainsKey("Rank"))
                        fields[headerMap["Rank"]] = data.Rank.ToString();
                    if (headerMap.ContainsKey("Score (1-10)"))
                        fields[headerMap["Score (1-10)"]] = data.NormalizedRating.ToString("F2");
                    if (headerMap.ContainsKey("Elo Rating"))
                        fields[headerMap["Elo Rating"]] = data.Rating.ToString("F2");
                    if (headerMap.ContainsKey("Matches Played"))
                        fields[headerMap["Matches Played"]] = data.Matches.ToString();
                    if (headerMap.ContainsKey("Wins"))
                        fields[headerMap["Wins"]] = data.Wins.ToString();
                    if (headerMap.ContainsKey("Losses"))
                        fields[headerMap["Losses"]] = data.Losses.ToString();
                    if (headerMap.ContainsKey("Draws"))
                        fields[headerMap["Draws"]] = data.Draws.ToString();
                    if (headerMap.ContainsKey("Rating Deviation"))
                        fields[headerMap["Rating Deviation"]] = data.RatingDeviation.ToString("F2");

                    lines[i] = string.Join(",", fields.Select(f => $"\"{f}\""));
                }

                File.WriteAllLines(CsvFile, lines, Encoding.UTF8);
                Console.WriteLine("CSV updated successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating CSV file: {ex.Message}");
            }
        }

        private List<string> ParseCsvLine(string line)
        {
            var fields = new List<string>();
            bool inQuotes = false;
            var currentField = new StringBuilder();

            foreach (char c in line)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }

            fields.Add(currentField.ToString());
            return fields;
        }
    }

    // Extension method for Gaussian distribution
    public static class RandomExtensions
    {
        public static double NextGaussian(this Random random)
        {
            double u1 = 1.0 - random.NextDouble();
            double u2 = 1.0 - random.NextDouble();
            return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
        }
    }
}
