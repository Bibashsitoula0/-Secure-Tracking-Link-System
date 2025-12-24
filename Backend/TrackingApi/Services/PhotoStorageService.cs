using System.IO;
using System.Threading.Tasks;

namespace TrackingApi.Services
{
    public class PhotoStorageService
    {
        private readonly ILogger<PhotoStorageService> _logger;
        private readonly string _storageBasePath;

        public PhotoStorageService(ILogger<PhotoStorageService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _storageBasePath = configuration["PhotoStorage:BasePath"] ?? "CapturedPhotos";
            
            // Create base directory if it doesn't exist
            if (!Directory.Exists(_storageBasePath))
            {
                Directory.CreateDirectory(_storageBasePath);
                _logger.LogInformation("Created photo storage directory: {Path}", _storageBasePath);
            }
        }

        public async Task<string> SavePhotoAsync(string sessionId, byte[] photoData, string extension = "jpg")
        {
            try
            {
                // Create session-specific directory
                var sessionPath = Path.Combine(_storageBasePath, sessionId);
                if (!Directory.Exists(sessionPath))
                {
                    Directory.CreateDirectory(sessionPath);
                }

                // Generate unique filename with timestamp
                var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff");
                var fileName = $"photo_{timestamp}.{extension}";
                var filePath = Path.Combine(sessionPath, fileName);

                // Save photo to disk
                await File.WriteAllBytesAsync(filePath, photoData);

                _logger.LogInformation("Photo saved: {FilePath}", filePath);
                return filePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving photo for session {SessionId}", sessionId);
                throw;
            }
        }

        public int GetPhotoCount(string sessionId)
        {
            try
            {
                var sessionPath = Path.Combine(_storageBasePath, sessionId);
                if (!Directory.Exists(sessionPath))
                {
                    return 0;
                }

                return Directory.GetFiles(sessionPath, "photo_*.*").Length;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting photo count for session {SessionId}", sessionId);
                return 0;
            }
        }

        public string[] GetPhotoPaths(string sessionId)
        {
            try
            {
                var sessionPath = Path.Combine(_storageBasePath, sessionId);
                if (!Directory.Exists(sessionPath))
                {
                    return Array.Empty<string>();
                }

                return Directory.GetFiles(sessionPath, "photo_*.*")
                    .OrderBy(f => f)
                    .ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting photo paths for session {SessionId}", sessionId);
                return Array.Empty<string>();
            }
        }

        public void DeleteSessionPhotos(string sessionId)
        {
            try
            {
                var sessionPath = Path.Combine(_storageBasePath, sessionId);
                if (Directory.Exists(sessionPath))
                {
                    Directory.Delete(sessionPath, true);
                    _logger.LogInformation("Deleted photos for session {SessionId}", sessionId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting photos for session {SessionId}", sessionId);
            }
        }

        public async Task<byte[]?> GetPhotoAsync(string sessionId, string fileName)
        {
            try
            {
                var filePath = Path.Combine(_storageBasePath, sessionId, fileName);
                if (File.Exists(filePath))
                {
                    return await File.ReadAllBytesAsync(filePath);
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading photo {FileName} for session {SessionId}", fileName, sessionId);
                return null;
            }
        }
    }
}
