using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace EloRankingSystem.Managers
{
    /// <summary>
    /// Manages image downloading, caching, and loading from Google Custom Search
    /// </summary>
    public class ImageManager
    {
        private readonly string cachePath;
        private readonly string cacheIndexPath;
        private Dictionary<string, string> cachedImages = new();
        private readonly HttpClient httpClient;
        private readonly SemaphoreSlim rateLimiter;

        private const string GOOGLE_API_BASE = "https://www.googleapis.com/customsearch/v1";
        private const int RATE_LIMIT_DELAY_MS = 667; // 1.5 requests per second

        public ImageManager(string datasetPath)
        {
            cachePath = Path.Combine(datasetPath, "ImageCache");
            cacheIndexPath = Path.Combine(cachePath, "cache_index.json");

            // Ensure cache directory exists
            if (!Directory.Exists(cachePath))
            {
                Directory.CreateDirectory(cachePath);
            }

            httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(10)
            };

            rateLimiter = new SemaphoreSlim(1, 1);

            LoadCacheIndex();
        }

        private void LoadCacheIndex()
        {
            try
            {
                if (File.Exists(cacheIndexPath))
                {
                    string json = File.ReadAllText(cacheIndexPath);
                    cachedImages = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                        ?? new Dictionary<string, string>();
                    Console.WriteLine($"Loaded cache index with {cachedImages.Count} entries");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading cache index: {ex.Message}");
                cachedImages = new Dictionary<string, string>();
            }
        }

        private void SaveCacheIndex()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(cachedImages, options);
                File.WriteAllText(cacheIndexPath, json);
                Console.WriteLine($"Saved cache index with {cachedImages.Count} entries");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving cache index: {ex.Message}");
            }
        }

        public async Task<BitmapImage?> GetImageAsync(string itemName, string keyword, string? apiKey, string? cxId)
        {
            string cacheKey = $"{itemName}_{keyword}";

            // Check if image is already cached
            if (cachedImages.ContainsKey(cacheKey))
            {
                return LoadImageFromFile(cachedImages[cacheKey]);
            }

            // Download image if API credentials are available
            if (!string.IsNullOrEmpty(apiKey) && !string.IsNullOrEmpty(cxId))
            {
                var imagePath = await DownloadImageAsync(itemName, keyword, apiKey, cxId);
                if (imagePath != null)
                {
                    cachedImages[cacheKey] = imagePath;
                    SaveCacheIndex();
                    return LoadImageFromFile(imagePath);
                }
            }

            return null;
        }

        private async Task<string?> DownloadImageAsync(string itemName, string keyword, string apiKey, string cxId)
        {
            try
            {
                // Rate limiting
                await rateLimiter.WaitAsync();
                try
                {
                    await Task.Delay(RATE_LIMIT_DELAY_MS);
                }
                finally
                {
                    rateLimiter.Release();
                }

                // Build search query
                string searchQuery = $"{itemName} {keyword}";
                string url = $"{GOOGLE_API_BASE}?key={apiKey}&cx={cxId}&q={Uri.EscapeDataString(searchQuery)}&searchType=image&num=1";

                // Search for image
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();
                var searchResult = JsonSerializer.Deserialize<GoogleSearchResponse>(jsonResponse);

                if (searchResult?.Items == null || searchResult.Items.Length == 0)
                {
                    Console.WriteLine($"No images found for: {searchQuery}");
                    return null;
                }

                string imageUrl = searchResult.Items[0].Link;

                // Download image
                var imageResponse = await httpClient.GetAsync(imageUrl);
                imageResponse.EnsureSuccessStatusCode();

                byte[] imageBytes = await imageResponse.Content.ReadAsByteArrayAsync();

                // Determine file extension
                string contentType = imageResponse.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
                string extension = contentType switch
                {
                    "image/png" => ".png",
                    "image/jpeg" => ".jpg",
                    "image/gif" => ".gif",
                    "image/webp" => ".webp",
                    _ => ".jpg"
                };

                // Save to cache
                string fileName = $"{itemName}_{keyword}_{Guid.NewGuid():N}{extension}";
                string filePath = Path.Combine(cachePath, fileName);

                await File.WriteAllBytesAsync(filePath, imageBytes);
                Console.WriteLine($"Downloaded and cached image: {fileName}");

                return filePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading image for {itemName}: {ex.Message}");
                return null;
            }
        }

        private BitmapImage? LoadImageFromFile(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze(); // Make it cross-thread accessible

                return bitmap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading image from {path}: {ex.Message}");
                return null;
            }
        }

        public void ClearCache()
        {
            try
            {
                foreach (var file in Directory.GetFiles(cachePath))
                {
                    if (file != cacheIndexPath)
                    {
                        File.Delete(file);
                    }
                }

                cachedImages.Clear();
                SaveCacheIndex();
                Console.WriteLine("Image cache cleared");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clearing cache: {ex.Message}");
            }
        }

        public int GetCachedImageCount() => cachedImages.Count;
    }

    // Google API response models
    internal class GoogleSearchResponse
    {
        public SearchItem[]? Items { get; set; }
    }

    internal class SearchItem
    {
        public string Link { get; set; } = string.Empty;
    }
}
