using System.Text.Json;
using TrackingApi.Models;

namespace TrackingApi.Services
{
    public class LocationStorageService
    {
        private readonly string _storagePath;
        private readonly ILogger<LocationStorageService> _logger;

        public LocationStorageService(IConfiguration configuration, ILogger<LocationStorageService> logger)
        {
            _logger = logger;
            _storagePath = configuration["PhotoStorage:Path"] ?? Path.Combine(Directory.GetCurrentDirectory(), "CapturedLocations");
            
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        /// <summary>
        /// Save location data to a JSON file
        /// </summary>
        public async Task SaveLocationAsync(string sessionId, LocationData location)
        {
            try
            {
                var sessionDir = Path.Combine(_storagePath, sessionId);
                if (!Directory.Exists(sessionDir))
                {
                    Directory.CreateDirectory(sessionDir);
                }

                // Create filename with timestamp
                var timestamp = location.Timestamp.ToString("yyyyMMdd_HHmmss_fff");
                var fileName = $"location_{timestamp}.json";
                var filePath = Path.Combine(sessionDir, fileName);

                var json = JsonSerializer.Serialize(location, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(filePath, json);

                _logger.LogInformation("Location saved: {FilePath}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving location for session {SessionId}", sessionId);
            }
        }

        /// <summary>
        /// Load all locations for a session from files
        /// </summary>
        public List<LocationData> LoadLocations(string sessionId)
        {
            try
            {
                var sessionDir = Path.Combine(_storagePath, sessionId);
                if (!Directory.Exists(sessionDir))
                {
                    return new List<LocationData>();
                }

                var locations = new List<LocationData>();
                var files = Directory.GetFiles(sessionDir, "location_*.json")
                    .OrderByDescending(f => f) // Most recent first
                    .ToList();

                foreach (var file in files)
                {
                    try
                    {
                        var json = File.ReadAllText(file);
                        var location = JsonSerializer.Deserialize<LocationData>(json);
                        if (location != null)
                        {
                            locations.Add(location);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error deserializing location file: {FilePath}", file);
                    }
                }

                return locations;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading locations for session {SessionId}", sessionId);
                return new List<LocationData>();
            }
        }

        /// <summary>
        /// Delete all location files for a session
        /// </summary>
        public bool DeleteLocations(string sessionId)
        {
            try
            {
                var sessionDir = Path.Combine(_storagePath, sessionId);
                if (Directory.Exists(sessionDir))
                {
                    Directory.Delete(sessionDir, true);
                    _logger.LogInformation("Deleted location directory for session {SessionId}", sessionId);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting locations for session {SessionId}", sessionId);
                return false;
            }
        }

        /// <summary>
        /// Get location file count for a session
        /// </summary>
        public int GetLocationCount(string sessionId)
        {
            try
            {
                var sessionDir = Path.Combine(_storagePath, sessionId);
                if (!Directory.Exists(sessionDir))
                {
                    return 0;
                }

                return Directory.GetFiles(sessionDir, "location_*.json").Length;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting location count for session {SessionId}", sessionId);
                return 0;
            }
        }
    }
}
