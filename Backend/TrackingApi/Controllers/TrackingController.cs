using Microsoft.AspNetCore.Mvc;
using TrackingApi.Models;
using TrackingApi.Services;

namespace TrackingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrackingController : ControllerBase
    {
        private readonly SessionService _sessionService;
        private readonly LocationStorageService _locationStorageService;
        private readonly ILogger<TrackingController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public TrackingController(SessionService sessionService, LocationStorageService locationStorageService, ILogger<TrackingController> logger, IHttpClientFactory httpClientFactory)
        {
            _sessionService = sessionService;
            _locationStorageService = locationStorageService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Submit location data for a session
        /// </summary>
        [HttpPost("location")]
        public async Task<ActionResult> SubmitLocation([FromBody] LocationData locationData)
        {
            try
            {
                // Validate session
                if (!_sessionService.ValidateSession(locationData.SessionId))
                {
                    return BadRequest(new { message = "Invalid or expired session" });
                }

                // Add metadata
                locationData.Timestamp = DateTime.UtcNow;
                locationData.UserAgent = Request.Headers.UserAgent.ToString();
                locationData.IpAddress = GetClientIpAddress();

                // Get location details via reverse geocoding
                try
                {
                    var locationDetails = await GetLocationDetailsAsync(locationData.Latitude, locationData.Longitude);
                    locationData.Country = locationDetails.Country;
                    locationData.District = locationDetails.District;
                    locationData.Area = locationDetails.Area;
                    locationData.City = locationDetails.City;
                    locationData.PlaceName = locationDetails.PlaceName;
                    locationData.Gaupalika = locationDetails.Gaupalika;
                    locationData.Tole = locationDetails.Tole;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to fetch location details for {Lat}, {Lng}", locationData.Latitude, locationData.Longitude);
                }

                // Store location in memory and on disk
                _sessionService.AddLocationData(locationData.SessionId, locationData);
                await _locationStorageService.SaveLocationAsync(locationData.SessionId, locationData);

                _logger.LogInformation(
                    "Location received for session {SessionId}: {Lat}, {Lng} - {City}, {Country}", 
                    locationData.SessionId, 
                    locationData.Latitude, 
                    locationData.Longitude,
                    locationData.City ?? "Unknown",
                    locationData.Country ?? "Unknown");

                return Ok(new { 
                    message = "Location received", 
                    timestamp = locationData.Timestamp 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting location");
                return StatusCode(500, "Failed to submit location");
            }
        }

        /// <summary>
        /// Record user consent
        /// </summary>
        [HttpPost("consent")]
        public ActionResult RecordConsent([FromBody] ConsentAcknowledgement consent)
        {
            try
            {
                if (!_sessionService.ValidateSession(consent.SessionId))
                {
                    return BadRequest(new { message = "Invalid or expired session" });
                }

                consent.ConsentTimestamp = DateTime.UtcNow;

                _logger.LogInformation(
                    "Consent recorded for session {SessionId}: Camera={Camera}, Mic={Mic}, Location={Location}",
                    consent.SessionId,
                    consent.CameraConsent,
                    consent.MicrophoneConsent,
                    consent.LocationConsent);

                return Ok(new { message = "Consent recorded", timestamp = consent.ConsentTimestamp });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording consent");
                return StatusCode(500, "Failed to record consent");
            }
        }

        private string? GetClientIpAddress()
        {
            return Request.Headers["X-Forwarded-For"].FirstOrDefault() 
                   ?? HttpContext.Connection.RemoteIpAddress?.ToString();
        }

        private async Task<(string? Country, string? District, string? Area, string? City, string? PlaceName, string? Gaupalika, string? Tole)> GetLocationDetailsAsync(double lat, double lng)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add("User-Agent", "ScammerTrack/1.0");
                httpClient.DefaultRequestHeaders.Add("Accept-Language", "en");
                
                // Using Nominatim (OpenStreetMap) reverse geocoding API with English language preference
                var url = $"https://nominatim.openstreetmap.org/reverse?format=json&lat={lat}&lon={lng}&zoom=18&addressdetails=1&accept-language=en";
                
                var response = await httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return (null, null, null, null, null, null, null);
                }

                var json = await response.Content.ReadAsStringAsync();
                var data = System.Text.Json.JsonDocument.Parse(json);
                var address = data.RootElement.GetProperty("address");
                
                string? country = address.TryGetProperty("country", out var c) ? c.GetString() : null;
                string? district = address.TryGetProperty("state", out var s) ? s.GetString() : 
                                  address.TryGetProperty("state_district", out var sd) ? sd.GetString() : null;
                string? area = address.TryGetProperty("region", out var rg) ? rg.GetString() : 
                              address.TryGetProperty("county", out var county) ? county.GetString() : null;
                string? city = address.TryGetProperty("city", out var ct) ? ct.GetString() : 
                              address.TryGetProperty("town", out var t) ? t.GetString() : 
                              address.TryGetProperty("village", out var v) ? v.GetString() : null;
                string? placeName = address.TryGetProperty("road", out var r) ? r.GetString() : 
                                   address.TryGetProperty("neighbourhood", out var n) ? n.GetString() : null;
                string? gaupalika = address.TryGetProperty("municipality", out var m) ? m.GetString() : 
                                   address.TryGetProperty("county", out var co2) ? co2.GetString() : null;
                string? tole = address.TryGetProperty("suburb", out var sb) ? sb.GetString() : 
                              address.TryGetProperty("neighbourhood", out var nb) ? nb.GetString() : 
                              address.TryGetProperty("hamlet", out var h) ? h.GetString() : null;

                return (country, district, area, city, placeName, gaupalika, tole);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reverse geocoding failed");
                return (null, null, null, null, null, null, null);
            }
        }
    }
}
