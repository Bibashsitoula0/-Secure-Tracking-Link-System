using Microsoft.AspNetCore.Mvc;
using TrackingApi.Services;

namespace TrackingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AudioController : ControllerBase
    {
        private readonly AudioStorageService _audioStorageService;
        private readonly SessionService _sessionService;
        private readonly ILogger<AudioController> _logger;

        public AudioController(AudioStorageService audioStorageService, SessionService sessionService, ILogger<AudioController> logger)
        {
            _audioStorageService = audioStorageService;
            _sessionService = sessionService;
            _logger = logger;
        }

        /// <summary>
        /// Upload audio chunk
        /// </summary>
        [HttpPost("upload")]
        public async Task<ActionResult> UploadAudio([FromBody] AudioUploadRequest request)
        {
            try
            {
                if (!_sessionService.ValidateSession(request.SessionId))
                {
                    return BadRequest(new { message = "Invalid or expired session" });
                }

                // Decode base64 audio data
                var audioBytes = Convert.FromBase64String(request.AudioData.Split(',')[1]);

                // Save audio file (filename generated automatically by service)
                var filePath = await _audioStorageService.SaveAudioAsync(request.SessionId, audioBytes);

                var totalAudio = _audioStorageService.GetAudioCount(request.SessionId);

                _logger.LogInformation("Audio uploaded for session {SessionId}. Total audio files: {Count}", 
                    request.SessionId, totalAudio);

                return Ok(new 
                { 
                    message = "Audio uploaded successfully",
                    fileName = Path.GetFileName(filePath),
                    totalAudio = totalAudio,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading audio");
                return StatusCode(500, "Failed to upload audio");
            }
        }

        /// <summary>
        /// Get audio file count for a session
        /// </summary>
        [HttpGet("count/{sessionId}")]
        public ActionResult<int> GetAudioCount(string sessionId)
        {
            try
            {
                var count = _audioStorageService.GetAudioCount(sessionId);
                return Ok(new { audioCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting audio count");
                return StatusCode(500, "Failed to get audio count");
            }
        }

        /// <summary>
        /// Get list of audio files for a session
        /// </summary>
        [HttpGet("list/{sessionId}")]
        public ActionResult GetAudioList(string sessionId)
        {
            try
            {
                var audioFiles = _audioStorageService.GetAudioFiles(sessionId);
                var count = audioFiles.Count;

                return Ok(new 
                { 
                    audioCount = count,
                    audioFiles = audioFiles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting audio list");
                return StatusCode(500, "Failed to get audio list");
            }
        }

        /// <summary>
        /// Download specific audio file
        /// </summary>
        [HttpGet("download/{sessionId}/{fileName}")]
        public ActionResult DownloadAudio(string sessionId, string fileName)
        {
            try
            {
                var filePath = _audioStorageService.GetAudioFilePath(sessionId, fileName);
                
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound(new { message = "Audio file not found" });
                }

                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, "audio/webm", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading audio");
                return StatusCode(500, "Failed to download audio");
            }
        }

        /// <summary>
        /// Delete all audio for a session
        /// </summary>
        [HttpDelete("delete/{sessionId}")]
        public ActionResult DeleteAudio(string sessionId)
        {
            try
            {
                var result = _audioStorageService.DeleteAudio(sessionId);
                
                if (result)
                {
                    return Ok(new { message = "Audio files deleted successfully" });
                }
                
                return NotFound(new { message = "No audio files found for this session" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting audio");
                return StatusCode(500, "Failed to delete audio");
            }
        }
    }

    public class AudioUploadRequest
    {
        public string SessionId { get; set; } = string.Empty;
        public string AudioData { get; set; } = string.Empty;
        public DateTime CapturedAt { get; set; }
    }
}
