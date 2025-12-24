using Microsoft.Extensions.Caching.Memory;
using TrackingApi.Models;

namespace TrackingApi.Services
{
    public class SessionService
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<SessionService> _logger;

        public SessionService(IMemoryCache cache, ILogger<SessionService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public TrackingSession CreateSession(string? description, int expirationHours)
        {
            var sessionId = GenerateSessionId();
            var session = new TrackingSession
            {
                SessionId = sessionId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(expirationHours),
                IsActive = true,
                Description = description ?? "Tracking Session"
            };

            _cache.Set(sessionId, session, session.ExpiresAt);
            _logger.LogInformation("Created session {SessionId} expiring at {ExpiresAt}", 
                sessionId, session.ExpiresAt);

            return session;
        }

        public TrackingSession? GetSession(string sessionId)
        {
            return _cache.Get<TrackingSession>(sessionId);
        }

        public bool ValidateSession(string sessionId)
        {
            var session = GetSession(sessionId);
            return session != null && session.IsActive && session.ExpiresAt > DateTime.UtcNow;
        }

        public void AddLocationData(string sessionId, LocationData locationData)
        {
            var session = GetSession(sessionId);
            if (session != null)
            {
                session.LocationHistory.Add(locationData);
                _cache.Set(sessionId, session, session.ExpiresAt);
                _logger.LogInformation("Added location data to session {SessionId}", sessionId);
            }
        }

        public void DeactivateSession(string sessionId)
        {
            var session = GetSession(sessionId);
            if (session != null)
            {
                session.IsActive = false;
                _cache.Set(sessionId, session, session.ExpiresAt);
                _logger.LogInformation("Deactivated session {SessionId}", sessionId);
            }
        }

        private string GenerateSessionId()
        {
            return Guid.NewGuid().ToString("N")[..16];
        }
    }
}
