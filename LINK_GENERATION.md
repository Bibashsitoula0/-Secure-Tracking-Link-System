# 🔗 Link Generation & Session Management Guide

## Overview

This system uses unique session-based links to enable permission-based tracking. Each link is time-limited and associated with a specific tracking session.

---

## 🎯 How It Works

1. **Administrator** creates a session via dashboard
2. System generates a unique session ID
3. Shareable link is created with session ID
4. **User** opens the link and sees consent screen
5. User clicks "Start Sharing" and grants permissions
6. Location data flows to backend
7. Session expires automatically or is manually deactivated

---

## 🔐 Session Generation

### Method 1: Using the Dashboard (Recommended)

#### Step 1: Open Dashboard
Navigate to `https://yourdomain.com/dashboard.html`

#### Step 2: Create Session
1. Enter session description (e.g., "Customer Support - Ticket #12345")
2. Set expiration time (default: 24 hours)
3. Click "Create Session"

#### Step 3: Copy Share Link
The system will display:
```
✅ Session Created Successfully!
Share this link with the user:
https://yourdomain.com/share?session=a1b2c3d4e5f6g7h8
```

#### Step 4: Share Link
Send the link to the user via:
- Email
- SMS
- Chat application
- QR code
- Any secure communication channel

---

### Method 2: Using API Directly

#### Create Session Endpoint
```http
POST https://api.yourdomain.com/api/session/create
Content-Type: application/json

{
  "description": "Customer Support Session",
  "expirationHours": 24
}
```

#### Response
```json
{
  "sessionId": "a1b2c3d4e5f6g7h8",
  "shareUrl": "https://yourdomain.com/share?session=a1b2c3d4e5f6g7h8",
  "expiresAt": "2025-12-23T10:30:00Z"
}
```

#### cURL Example
```bash
curl -X POST https://api.yourdomain.com/api/session/create \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Customer Support Session",
    "expirationHours": 24
  }'
```

#### PowerShell Example
```powershell
$body = @{
    description = "Customer Support Session"
    expirationHours = 24
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://api.yourdomain.com/api/session/create" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

#### JavaScript Example
```javascript
async function createSession(description, hours) {
    const response = await fetch('https://api.yourdomain.com/api/session/create', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            description: description,
            expirationHours: hours
        })
    });
    
    const data = await response.json();
    console.log('Share this link:', data.shareUrl);
    return data;
}

// Usage
createSession('Customer Support - Case #123', 24);
```

---

## 📱 Sharing Methods

### 1. Direct Link
Simply send the URL:
```
https://yourdomain.com/share?session=a1b2c3d4e5f6g7h8
```

### 2. QR Code
Generate a QR code for mobile devices:

#### Using Online Tool
- Visit qr-code-generator.com
- Paste session URL
- Download QR code image
- Share via email/messaging

#### Programmatic Generation (Node.js)
```javascript
const QRCode = require('qrcode');

async function generateQR(sessionUrl) {
    try {
        const qrCodeDataUrl = await QRCode.toDataURL(sessionUrl);
        console.log('QR Code generated:', qrCodeDataUrl);
        return qrCodeDataUrl;
    } catch (err) {
        console.error(err);
    }
}

generateQR('https://yourdomain.com/share?session=a1b2c3d4e5f6g7h8');
```

### 3. Shortened URL
Use URL shortener for easier sharing:

#### Bitly Example
```bash
curl -X POST https://api-ssl.bitly.com/v4/shorten \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "long_url": "https://yourdomain.com/share?session=a1b2c3d4e5f6g7h8",
    "domain": "bit.ly"
  }'
```

### 4. Email Template
```html
<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>Session Invitation</title>
</head>
<body style="font-family: Arial, sans-serif; padding: 20px; background: #f5f5f5;">
    <div style="max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px;">
        <h2 style="color: #333;">You've Been Invited to a Secure Session</h2>
        <p>Hello,</p>
        <p>You have been invited to join a secure tracking session for support purposes.</p>
        
        <div style="background: #f0f7ff; padding: 20px; border-radius: 8px; margin: 20px 0;">
            <p style="margin: 0;"><strong>Session Details:</strong></p>
            <p style="margin: 10px 0;">Description: Customer Support</p>
            <p style="margin: 10px 0;">Expires: 24 hours from now</p>
        </div>
        
        <p><strong>What You Need to Do:</strong></p>
        <ol>
            <li>Click the button below to open the session</li>
            <li>Review the permissions being requested</li>
            <li>Click "Start Sharing" to begin</li>
            <li>Grant camera, microphone, and location permissions when prompted</li>
        </ol>
        
        <div style="text-align: center; margin: 30px 0;">
            <a href="https://yourdomain.com/share?session=a1b2c3d4e5f6g7h8" 
               style="display: inline-block; padding: 15px 30px; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; text-decoration: none; border-radius: 8px; font-weight: bold;">
                🔒 Open Secure Session
            </a>
        </div>
        
        <p style="color: #666; font-size: 12px; margin-top: 30px;">
            <strong>Privacy Notice:</strong> This session requires explicit permission to access your camera, microphone, and location. 
            You can stop sharing at any time by clicking the "Stop Sharing" button.
        </p>
        
        <p style="color: #666; font-size: 12px;">
            If you didn't expect this invitation, please ignore this email.
        </p>
    </div>
</body>
</html>
```

### 5. SMS Template
```
You've been invited to a secure session.

Click here to join:
https://yourdomain.com/share?session=a1b2c3d4e5f6g7h8

You'll be asked to grant permissions for camera, microphone, and location. 
You can stop sharing at any time.

This link expires in 24 hours.
```

---

## 🔍 Session Management

### Validate Session
Check if session is still active:
```http
GET https://api.yourdomain.com/api/session/validate/a1b2c3d4e5f6g7h8
```

**Response (Valid):**
```json
{
  "sessionId": "a1b2c3d4e5f6g7h8",
  "description": "Customer Support Session",
  "expiresAt": "2025-12-23T10:30:00Z",
  "isActive": true
}
```

**Response (Invalid):**
```json
{
  "message": "Session not found or expired"
}
```

### Get Session Details
Retrieve full session info including location history:
```http
GET https://api.yourdomain.com/api/session/details/a1b2c3d4e5f6g7h8
```

**Response:**
```json
{
  "sessionId": "a1b2c3d4e5f6g7h8",
  "description": "Customer Support Session",
  "createdAt": "2025-12-22T10:30:00Z",
  "expiresAt": "2025-12-23T10:30:00Z",
  "isActive": true,
  "locationCount": 15,
  "locations": [
    {
      "sessionId": "a1b2c3d4e5f6g7h8",
      "latitude": 37.7749,
      "longitude": -122.4194,
      "accuracy": 20.5,
      "timestamp": "2025-12-22T10:35:00Z",
      "userAgent": "Mozilla/5.0...",
      "ipAddress": "192.168.1.100"
    }
  ]
}
```

### Deactivate Session
Manually end a session before expiration:
```http
POST https://api.yourdomain.com/api/session/deactivate/a1b2c3d4e5f6g7h8
```

**Response:**
```json
{
  "message": "Session deactivated"
}
```

---

## ⚙️ Advanced Configuration

### Custom Session Duration
```javascript
// Create 48-hour session
createSession('Long Support Session', 48);

// Create 1-hour session
createSession('Quick Check', 1);

// Create 7-day session (max recommended)
createSession('Extended Monitoring', 168);
```

### Bulk Session Creation
```javascript
async function createMultipleSessions(count, description, hours) {
    const sessions = [];
    
    for (let i = 0; i < count; i++) {
        const session = await createSession(
            `${description} - ${i + 1}`,
            hours
        );
        sessions.push(session);
    }
    
    return sessions;
}

// Create 10 sessions
const sessions = await createMultipleSessions(10, 'Support Session', 24);
sessions.forEach(s => console.log(s.shareUrl));
```

### Session Analytics
```javascript
async function getSessionStats(sessionId) {
    const response = await fetch(
        `https://api.yourdomain.com/api/session/details/${sessionId}`
    );
    const data = await response.json();
    
    return {
        totalUpdates: data.locationCount,
        duration: Date.now() - new Date(data.createdAt).getTime(),
        isActive: data.isActive,
        locations: data.locations
    };
}
```

---

## 🛠️ Integration Examples

### Ticketing System Integration
```javascript
// When creating support ticket, generate tracking session
async function createTicketWithTracking(ticketData) {
    // Create support ticket
    const ticket = await createTicket(ticketData);
    
    // Create tracking session
    const session = await createSession(
        `Support Ticket #${ticket.id}`,
        24
    );
    
    // Add session URL to ticket
    ticket.trackingUrl = session.shareUrl;
    await updateTicket(ticket);
    
    // Send to customer
    await sendEmail(ticket.customerEmail, {
        subject: `Support Ticket #${ticket.id} - Tracking Link`,
        body: `Click here to share your session: ${session.shareUrl}`
    });
    
    return { ticket, session };
}
```

### CRM Integration
```javascript
// Add tracking link to customer record
async function addTrackingToCustomer(customerId) {
    const customer = await getCustomer(customerId);
    
    const session = await createSession(
        `Customer Session - ${customer.name}`,
        48
    );
    
    await updateCustomerRecord(customerId, {
        trackingSessionId: session.sessionId,
        trackingUrl: session.shareUrl
    });
    
    return session;
}
```

---

## 📊 Session Monitoring Dashboard

Create a real-time monitoring view:

```javascript
// Monitor all active sessions
async function monitorActiveSessions() {
    const sessions = await getAllActiveSessions();
    
    sessions.forEach(async (session) => {
        const details = await getSessionDetails(session.sessionId);
        
        console.log(`Session: ${session.sessionId}`);
        console.log(`Updates: ${details.locationCount}`);
        console.log(`Last Update: ${details.locations[0]?.timestamp}`);
        console.log(`Expires: ${session.expiresAt}`);
        console.log('---');
    });
}

// Run every 30 seconds
setInterval(monitorActiveSessions, 30000);
```

---

## 🔒 Security Best Practices

1. **Never Share Session IDs Publicly**: Only send links directly to intended recipients
2. **Use Appropriate Expiration Times**: Shorter is better for security
3. **Deactivate When Done**: Manually close sessions after use
4. **Monitor for Abuse**: Check logs for unusual patterns
5. **Secure Communication**: Send links via secure channels (encrypted email, SMS)
6. **Document Usage**: Keep records of who received which session links
7. **Regular Cleanup**: Periodically review and remove expired sessions

---

## 📞 Support & Troubleshooting

### User Can't Open Link
- Verify link hasn't expired
- Check session is still active
- Ensure HTTPS is used
- Test in different browser

### Permissions Not Working
- Confirm user clicked "Start Sharing"
- Verify site is using HTTPS
- Check browser permission settings
- Try different browser

### No Location Updates
- Verify session is validated
- Check network connectivity
- Review browser console for errors
- Confirm API is reachable

---

**For technical details, see [DEPLOYMENT.md](DEPLOYMENT.md) and [SECURITY.md](SECURITY.md)**
