# 🔒 Secure Tracking Link System

## Overview

A **legal, permission-based** tracking link system built with ASP.NET Core Web API backend and vanilla HTML/JavaScript frontend. This system enables consensual location and media sharing through explicit user permission requests.

## ⚠️ Legal Notice

This system is designed **EXCLUSIVELY** for:
- ✅ Authorized customer support sessions
- ✅ Consensual remote assistance
- ✅ Legal business applications with explicit user consent
- ✅ Security research with proper authorization

**Prohibited Uses:**
- ❌ Unauthorized surveillance
- ❌ Privacy violations
- ❌ Any illegal activities
- ❌ Hidden or deceptive tracking

**Users are solely responsible for legal compliance in their jurisdiction.**

---

## 🎯 Features

### Security & Consent
- 🔐 HTTPS-only operation
- ✅ Explicit user consent required
- 🔘 Clear "Start Sharing" button
- 📋 Transparent permission requests
- ⏹️ User-controlled stop mechanism
- ⏰ Time-limited sessions

### Functionality
- 📍 Real-time location tracking (with consent)
- 📹 Camera access (local preview)
- 🎤 Microphone access (WebRTC-ready)
- � **Automatic photo capture at 50 photos/second**
- 💾 **Photos saved to server in session folders**
- 🖼️ **Photo viewer gallery with download/delete**
- �🔗 Unique session links
- 📊 Session management dashboard
- 📈 Location history tracking

### Technical
- Backend: ASP.NET Core 8.0 Web API
- Frontend: Vanilla HTML/CSS/JavaScript
- APIs: Geolocation API, getUserMedia API
- Session management: In-memory caching
- CORS configured for security

---

## 📁 Project Structure

```
ScammerTrack/
├── Backend/
│   └── TrackingApi/
│       ├── Controllers/
│       │   ├── SessionController.cs      # Session lifecycle management
│       │   ├── TrackingController.cs      # Location/consent handling
│       │   └── PhotoController.cs         # Photo upload/download/management
│       ├── Models/
│       │   └── TrackingModels.cs         # Data models
│       ├── Services/
│       │   ├── SessionService.cs          # Business logic
│       │   └── PhotoStorageService.cs     # Photo file management
│       ├── Program.cs                     # App configuration
│       ├── TrackingApi.csproj            # Project file
│       └── appsettings.json              # Configuration
├── Frontend/
│   ├── dashboard.html                     # Admin dashboard
│   ├── share.html                         # User consent page
│   ├── photos.html                        # Photo gallery viewer
│   └── tracking.js                        # Client-side logic
├── SECURITY.md                            # Security documentation
├── DEPLOYMENT.md                          # Deployment guide
├── LINK_GENERATION.md                     # Link sharing guide
└── README.md                              # This file
```

---

## 🚀 Quick Start

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Modern web browser
- HTTPS development certificate

### 1. Backend Setup

```powershell
# Navigate to backend directory
cd Backend/TrackingApi

# Trust the development certificate
dotnet dev-certs https --trust

# Restore dependencies
dotnet restore

# Run the API
dotnet run
```

The API will be available at:
- `https://localhost:5000`
- Swagger UI: `https://localhost:5000/swagger`

### 2. Frontend Setup

#### Option A: Using Live Server (VS Code)
1. Install "Live Server" extension in VS Code
2. Open `Frontend/dashboard.html`
3. Right-click → "Open with Live Server"

#### Option B: Using Python
```powershell
cd Frontend
python -m http.server 8000 --bind localhost
```

#### Option C: Using Node.js
```powershell
cd Frontend
npx http-server -p 8000 -a localhost --ssl
```

### 3. Test the System

1. **Open Dashboard**: Navigate to `http://localhost:8000/dashboard.html`
2. **Create Session**: Enter description and click "Create Session"
3. **Copy Link**: Copy the generated share URL6. **View Photos**: Click "View Photos" button in dashboard

---

## 📸 Photo Capture Feature

### Automatic Photo Capture
- **Rate**: 50 photos per second (20ms interval)
- **Format**: JPEG with 80% quality
- **Storage**: Server-side in session-specific folders
- **Resolution**: Matches camera feed resolution
- **Start**: Automatic when "Start Sharing" is clicked
- **Stop**: Automatic when "Stop Sharing" is clicked

### Photo Management
1. **View Photos**: Open `photos.html?session=YOUR_SESSION_ID`
2. **Auto-refresh**: Gallery updates every 2 seconds
3. **Full-size view**: Click any photo to view full size
4. **Download**: Download individual or all photos
5. **Delete**: Remove all photos for a session

### Storage Location
```
CapturedPhotos/
└── {sessionId}/
    ├── photo_20251222_143025_001.jpg
    ├── photo_20251222_143025_021.jpg
    ├── photo_20251222_143025_041.jpg
    └── ...
```4. **Open Share Page**: Paste URL in new tab
5. **Grant Permissions**: Click "Start Sharing" and allow permissions
6. **Verify**: Check dashboard for location updates

---

## 📖 Usage Guide

### Creating a Session

#### Via Dashboard
1. Open `dashboard.html`
2. Fill in session description
3. Set expiration time (hours)
4. Click "Create Session"
5. Copy and share the generated link

#### Via API
```bash
cur**Automatic photo capture starts (50/second)**
7. Location updates sent to server
8. Camera preview shown locally
9. User can click "Stop Sharing" at any time
10. **Photos saved in server folder for review**rationHours":24}'
```

### Sharing the Link

Send the generated URL to the user via:
- Email
- SMS
- Chat application
- QR code

Example link:
```
https://localhost:5000/share?session=a1b2c3d4e5f6g7h8
```

### User Flow

1. User opens the shared link
2. Sees consent screen with clear explanations
3. Clicks "Start Sharing" button
4. Browser prompts for permissions:
   - 📍 Location
   - 📹 Camera
   - 🎤 Microphone
5. User grants permissions
6. Location updates sent to server
7. Camera preview shown locally
8. User can click "Stop Sharing" at any time

---

## 🔧 API Endpoints

### Session Management

#### Create Session
```http
POST /api/session/create
Content-Type: application/json

{
  "description": "Customer Support",
  "expirationHours": 24
}
```

#### Validate Session
```http
GET /api/session/validate/{sessionId}
```

#### Get Session Details
```http
GET /api/session/details/{sessionId}
```

#### Deactivate Session
```http
POST /api/session/deactivate/{sessionId}
### Photo Management

#### Upload Photo
```http
POST /api/photo/upload
Content-Type: application/json

{
  "sessionId": "abc123",
  "photoData": "data:image/jpeg;base64,...",
  "capturedAt": "2025-12-22T10:30:00Z"
}
```

#### Get Photo Count
```http
GET /api/photo/count/{sessionId}
```

#### List Photos
```http
GET /api/photo/list/{sessionId}
```

#### Download Photo
```http
GET /api/photo/download/{sessionId}/{fileName}
```

#### Delete Session Photos
```http
DELETE /api/photo/delete/{sessionId}
```

```

### Tracking

#### Submit Location
```http
POST /api/tracking/location
Content-Type: application/json

{
  "sessionId": "abc123",
  "latitude": 37.7749,
  "longitude": -122.4194,
  "accuracy": 20.5
}
```

#### Record Consent
```http
POST /api/tracking/consent
Content-Type: application/json

{
  "sessionId": "abc123",
  "cameraConsent": true,
  "microphoneConsent": true,
  "locationConsent": true
}
```

---

## 🛡️ Security Features

### Implemented
- ✅ HTTPS enforcement
- ✅ CORS policy
- ✅ Session expiration
- ✅ Explicit user consent
- ✅ Clear UI messaging
- ✅ Revocable permissions
- ✅ Audit logging
- ✅ Input validation

### Recommended (Production)
- 🔐 JWT authentication
- 🚦 Rate limiting
- 🔒 Database encryption
- 📊 Advanced monitoring
- 🛡️ WAF protection
- 🔍 Penetration testing

**See [SECURITY.md](SECURITY.md) for comprehensive security documentation.**

---

## 🌐 Deployment

### Quick Deployment Options

#### 1. Windows + IIS
```powershell
cd Backend/TrackingApi
dotnet publish -c Release -o ./publish
# Copy to IIS website directory
# Configure HTTPS binding
```

#### 2. Linux + Nginx
```bash
dotnet publish -c Release
sudo systemctl enable trackingapi
sudo systemctl start trackingapi
```

#### 3. Docker
```bash
docker-compose up -d
```

**See [DEPLOYMENT.md](DEPLOYMENT.md) for detailed deployment instructions.**

---

## 📚 Documentation

- **[SECURITY.md](SECURITY.md)** - Security best practices and compliance
- **[DEPLOYMENT.md](DEPLOYMENT.md)** - Production deployment guide
- **[LINK_GENERATION.md](LINK_GENERATION.md)** - Session and link management

---

## 🔍 Browser Compatibility

| Feature | Chrome | Firefox | Safari | Edge |
|---------|--------|---------|--------|------|
| Geolocation | ✅ 5+ | ✅ 3.5+ | ✅ 5+ | ✅ 12+ |
| getUserMedia | ✅ 53+ | ✅ 36+ | ✅ 11+ | ✅ 12+ |
| HTTPS Required | ✅ | ✅ | ✅ | ✅ |

**All features require HTTPS in production.**

---

## 🐛 Troubleshooting

### API won't start
```powershell
# Check port availability
netstat -ano | findstr :5000

# Trust HTTPS certificate
dotnet dev-certs https --trust
```

### CORS errors
- Verify frontend URL in `Program.cs` CORS policy
- Ensure `UseCors()` is before `UseAuthorization()`

### Permissions not requesting
- Confirm page is loaded via HTTPS
- Check browser console for errors
- Verify browser permissions settings
- Try in incognito mode

### Location not updating
- Validate session is active
- Check network connectivity
- Review browser console
- Verify API endpoint accessibility

---

## 🤝 Contributing

This is a security-sensitive project. When contributing:

1. Follow secure coding practices
2. Never introduce hidden tracking mechanisms
3. Maintain explicit consent requirements
4. Document all security implications
5. Test thoroughly before submitting

---

## 📄 License

This software is provided for **educational and legitimate business purposes only**. 

**YOU ARE SOLELY RESPONSIBLE FOR:**
- Obtaining proper consent
- Complying with local laws
- Respecting privacy rights
- Implementing appropriate security
- Any consequences of misuse

The authors assume **NO LIABILITY** for misuse of this software.

---

## 🆘 Support

For issues, questions, or concerns:

1. Check [SECURITY.md](SECURITY.md) for security questions
2. Check [DEPLOYMENT.md](DEPLOYMENT.md) for deployment issues
3. Check [LINK_GENERATION.md](LINK_GENERATION.md) for usage questions
4. Review browser console for errors
5. Check API logs for backend issues

---

## ✅ Checklist for Production

- [ ] SSL/TLS certificates installed
- [ ] CORS policy updated with production domains
- [ ] Authentication/authorization implemented
- [ ] Rate limiting configured
- [ ] Logging and monitoring enabled
- [ ] Error handling reviewed
- [ ] Security audit completed
- [ ] Privacy policy published
- [ ] Terms of service published
- [ ] Legal compliance verified
- [ ] Backup strategy implemented
- [ ] Incident response plan prepared

---

**Built with security and consent in mind. Use responsibly.** 🔒

*Last Updated: December 2025*
