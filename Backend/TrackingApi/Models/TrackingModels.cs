namespace TrackingApi.Models
{
    public class TrackingSession
    {
        public string SessionId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
        public List<LocationData> LocationHistory { get; set; } = new();
    }

    public class LocationData
    {
        public string SessionId { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double? Accuracy { get; set; }
        public DateTime Timestamp { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        public string? Country { get; set; }
        public string? District { get; set; }
        public string? Area { get; set; }
        public string? City { get; set; }
        public string? PlaceName { get; set; }
        public string? Gaupalika { get; set; }
        public string? Tole { get; set; }
    }

    public class SessionCreateRequest
    {
        public string? Description { get; set; }
        public int ExpirationHours { get; set; } = 24;
    }

    public class SessionResponse
    {
        public string SessionId { get; set; } = string.Empty;
        public string ShareUrl { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }

    public class ConsentAcknowledgement
    {
        public string SessionId { get; set; } = string.Empty;
        public bool CameraConsent { get; set; }
        public bool MicrophoneConsent { get; set; }
        public bool LocationConsent { get; set; }
        public DateTime ConsentTimestamp { get; set; }
    }

    public class PhotoUploadRequest
    {
        public string SessionId { get; set; } = string.Empty;
        public string PhotoData { get; set; } = string.Empty; // Base64 encoded
        public DateTime CapturedAt { get; set; }
    }

    public class PhotoUploadResponse
    {
        public string FilePath { get; set; } = string.Empty;
        public int TotalPhotos { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
