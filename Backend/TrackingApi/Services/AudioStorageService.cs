using System.Text.Json;
using TrackingApi.Models;

namespace TrackingApi.Services
{
    public class AudioStorageService
    {
        private readonly string _storagePath;
        private readonly ILogger<AudioStorageService> _logger;

        public AudioStorageService(IConfiguration configuration, ILogger<AudioStorageService> logger)
        {
            _logger = logger;
            _storagePath = Path.Combine(Directory.GetCurrentDirectory(), "CapturedAudio");
            
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
                _logger.LogInformation("Created audio storage directory: {Path}", _storagePath);
            }
        }

        /// <summary>
        /// Save video data to a file
        /// </summary>
        public async Task<string> SaveAudioAsync(string sessionId, byte[] audioData, string extension = "webm")
        {
            try
            {
                var sessionDir = Path.Combine(_storagePath, sessionId);
                if (!Directory.Exists(sessionDir))
                {
                    Directory.CreateDirectory(sessionDir);
                }

                // Generate unique filename with timestamp
                var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff");
                var fileName = $"video_{timestamp}.{extension}";
                var filePath = Path.Combine(sessionDir, fileName);

                // Save audio to disk
                await File.WriteAllBytesAsync(filePath, audioData);

                _logger.LogInformation("Audio saved: {FilePath}", filePath);
                return filePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving audio for session {SessionId}", sessionId);
                throw;
            }
        }

        /// <summary>
        /// Get all audio files for a session
        /// </summary>
        public List<string> GetAudioFiles(string sessionId)
        {
            try
            {
                var sessionDir = Path.Combine(_storagePath, sessionId);
                if (!Directory.Exists(sessionDir))
                {
                    return new List<string>();
                }

                return Directory.GetFiles(sessionDir, "video_*.webm")
                    .Select(Path.GetFileName)
                    .Where(f => f != null)
                    .Select(f => f!)
                    .OrderByDescending(f => f)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting audio files for session {SessionId}", sessionId);
                return new List<string>();
            }
        }

        /// <summary>
        /// Get audio file count for a session
        /// </summary>
        public int GetAudioCount(string sessionId)
        {
            try
            {
                var sessionDir = Path.Combine(_storagePath, sessionId);
                if (!Directory.Exists(sessionDir))
                {
                    return 0;
                }

                return Directory.GetFiles(sessionDir, "video_*.*").Length;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting audio count for session {SessionId}", sessionId);
                return 0;
            }
        }

        /// <summary>
        /// Delete all audio files for a session
        /// </summary>
        public bool DeleteAudio(string sessionId)
        {
            try
            {
                var sessionDir = Path.Combine(_storagePath, sessionId);
                if (Directory.Exists(sessionDir))
                {
                    Directory.Delete(sessionDir, true);
                    _logger.LogInformation("Deleted audio directory for session {SessionId}", sessionId);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting audio for session {SessionId}", sessionId);
                return false;
            }
        }

        /// <summary>
        /// Get audio file path
        /// </summary>
        public string GetAudioFilePath(string sessionId, string fileName)
        {
            return Path.Combine(_storagePath, sessionId, fileName);
        }
    }
}
