using Microsoft.AspNetCore.Mvc;
using TrackingApi.Models;
using TrackingApi.Services;

namespace TrackingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhotoController : ControllerBase
    {
        private readonly SessionService _sessionService;
        private readonly PhotoStorageService _photoStorageService;
        private readonly ILogger<PhotoController> _logger;

        public PhotoController(
            SessionService sessionService,
            PhotoStorageService photoStorageService,
            ILogger<PhotoController> logger)
        {
            _sessionService = sessionService;
            _photoStorageService = photoStorageService;
            _logger = logger;
        }

        /// <summary>
        /// Upload a captured photo
        /// </summary>
        [HttpPost("upload")]
        public async Task<ActionResult<PhotoUploadResponse>> UploadPhoto([FromBody] PhotoUploadRequest request)
        {
            try
            {
                // Validate session
                if (!_sessionService.ValidateSession(request.SessionId))
                {
                    return BadRequest(new { message = "Invalid or expired session" });
                }

                // Decode base64 photo data
                byte[] photoBytes;
                try
                {
                    // Remove data URL prefix if present (e.g., "data:image/jpeg;base64,")
                    var base64Data = request.PhotoData;
                    if (base64Data.Contains(","))
                    {
                        base64Data = base64Data.Split(',')[1];
                    }
                    photoBytes = Convert.FromBase64String(base64Data);
                }
                catch (FormatException)
                {
                    return BadRequest(new { message = "Invalid photo data format" });
                }

                // Save photo
                var filePath = await _photoStorageService.SavePhotoAsync(request.SessionId, photoBytes);
                var totalPhotos = _photoStorageService.GetPhotoCount(request.SessionId);

                _logger.LogInformation(
                    "Photo uploaded for session {SessionId}. Total photos: {TotalPhotos}",
                    request.SessionId,
                    totalPhotos);

                return Ok(new PhotoUploadResponse
                {
                    FilePath = filePath,
                    TotalPhotos = totalPhotos,
                    Timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading photo");
                return StatusCode(500, "Failed to upload photo");
            }
        }

        /// <summary>
        /// Get photo count for a session
        /// </summary>
        [HttpGet("count/{sessionId}")]
        public ActionResult<int> GetPhotoCount(string sessionId)
        {
            try
            {
                var session = _sessionService.GetSession(sessionId);
                if (session == null)
                {
                    return NotFound(new { message = "Session not found" });
                }

                var count = _photoStorageService.GetPhotoCount(sessionId);
                return Ok(new { sessionId, photoCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting photo count");
                return StatusCode(500, "Failed to get photo count");
            }
        }

        /// <summary>
        /// Get list of photos for a session
        /// </summary>
        [HttpGet("list/{sessionId}")]
        public ActionResult GetPhotoList(string sessionId)
        {
            try
            {
                var session = _sessionService.GetSession(sessionId);
                if (session == null)
                {
                    return NotFound(new { message = "Session not found" });
                }

                var photos = _photoStorageService.GetPhotoPaths(sessionId);
                return Ok(new
                {
                    sessionId,
                    photoCount = photos.Length,
                    photos = photos.Select(p => new
                    {
                        fileName = Path.GetFileName(p),
                        path = p,
                        size = new FileInfo(p).Length
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting photo list");
                return StatusCode(500, "Failed to get photo list");
            }
        }

        /// <summary>
        /// Download a specific photo
        /// </summary>
        [HttpGet("download/{sessionId}/{fileName}")]
        public async Task<ActionResult> DownloadPhoto(string sessionId, string fileName)
        {
            try
            {
                var session = _sessionService.GetSession(sessionId);
                if (session == null)
                {
                    return NotFound(new { message = "Session not found" });
                }

                var photoData = await _photoStorageService.GetPhotoAsync(sessionId, fileName);
                if (photoData == null)
                {
                    return NotFound(new { message = "Photo not found" });
                }

                return File(photoData, "image/jpeg", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading photo");
                return StatusCode(500, "Failed to download photo");
            }
        }

        /// <summary>
        /// Delete all photos for a session
        /// </summary>
        [HttpDelete("delete/{sessionId}")]
        public ActionResult DeleteSessionPhotos(string sessionId)
        {
            try
            {
                var session = _sessionService.GetSession(sessionId);
                if (session == null)
                {
                    return NotFound(new { message = "Session not found" });
                }

                _photoStorageService.DeleteSessionPhotos(sessionId);
                return Ok(new { message = "Photos deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting photos");
                return StatusCode(500, "Failed to delete photos");
            }
        }
    }
}
