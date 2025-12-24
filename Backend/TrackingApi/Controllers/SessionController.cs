using Microsoft.AspNetCore.Mvc;
using TrackingApi.Models;
using TrackingApi.Services;

namespace TrackingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionController : ControllerBase
    {
        private readonly SessionService _sessionService;
        private readonly LocationStorageService _locationStorageService;
        private readonly ILogger<SessionController> _logger;

        public SessionController(SessionService sessionService, LocationStorageService locationStorageService, ILogger<SessionController> logger)
        {
            _sessionService = sessionService;
            _locationStorageService = locationStorageService;
            _logger = logger;
        }

        /// <summary>
        /// Create a new tracking session
        /// </summary>
        [HttpPost("create")]
        public ActionResult<SessionResponse> CreateSession([FromBody] SessionCreateRequest request)
        {
            try
            {
                var session = _sessionService.CreateSession(
                    request.Description, 
                    request.ExpirationHours);

                // Backend now serves both API and frontend files
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var shareUrl = $"{baseUrl}/share.html?session={session.SessionId}";

                return Ok(new SessionResponse
                {
                    SessionId = session.SessionId,
                    ShareUrl = shareUrl,
                    ExpiresAt = session.ExpiresAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating session");
                return StatusCode(500, "Failed to create session");
            }
        }

        /// <summary>
        /// Validate a session
        /// </summary>
        [HttpGet("validate/{sessionId}")]
        public ActionResult ValidateSession(string sessionId)
        {
            var isValid = _sessionService.ValidateSession(sessionId);
            
            if (!isValid)
            {
                return NotFound(new { message = "Session not found or expired" });
            }

            var session = _sessionService.GetSession(sessionId);
            return Ok(new
            {
                sessionId = session!.SessionId,
                description = session.Description,
                expiresAt = session.ExpiresAt,
                isActive = session.IsActive
            });
        }

        /// <summary>
        /// Get session details and location history
        /// </summary>
        [HttpGet("details/{sessionId}")]
        public ActionResult GetSessionDetails(string sessionId)
        {
            var session = _sessionService.GetSession(sessionId);
            
            if (session == null)
            {
                return NotFound(new { message = "Session not found" });
            }

            // Load locations from disk storage
            var savedLocations = _locationStorageService.LoadLocations(sessionId);
            var locationsToReturn = savedLocations.Any() ? savedLocations : session.LocationHistory;

            return Ok(new
            {
                sessionId = session.SessionId,
                description = session.Description,
                createdAt = session.CreatedAt,
                expiresAt = session.ExpiresAt,
                isActive = session.IsActive,
                locationCount = locationsToReturn.Count,
                locations = locationsToReturn.OrderByDescending(l => l.Timestamp)
            });
        }

        /// <summary>
        /// Deactivate a session
        /// </summary>
        [HttpPost("deactivate/{sessionId}")]
        public ActionResult DeactivateSession(string sessionId)
        {
            var session = _sessionService.GetSession(sessionId);
            
            if (session == null)
            {
                return NotFound(new { message = "Session not found" });
            }

            _sessionService.DeactivateSession(sessionId);
            return Ok(new { message = "Session deactivated" });
        }
    }
}
