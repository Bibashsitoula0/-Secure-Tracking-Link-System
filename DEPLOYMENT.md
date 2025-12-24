# 🚀 Deployment Guide - Tracking Link System

## Prerequisites

- .NET 8.0 SDK or later
- IIS or Linux hosting with Kestrel
- Valid SSL/TLS certificate
- Modern web server (Nginx, Apache, or IIS)

---

## 📦 Backend Deployment (ASP.NET Core API)

### Option 1: Windows with IIS

#### Step 1: Publish the Application
```powershell
cd Backend/TrackingApi
dotnet publish -c Release -o ./publish
```

#### Step 2: Install .NET Hosting Bundle
Download and install from: https://dotnet.microsoft.com/download/dotnet/8.0

#### Step 3: Configure IIS
1. Open IIS Manager
2. Create new application pool:
   - Name: `TrackingApi`
   - .NET CLR Version: `No Managed Code`
   - Managed Pipeline Mode: `Integrated`
   
3. Create new website:
   - Site name: `TrackingApi`
   - Application pool: `TrackingApi`
   - Physical path: `C:\inetpub\TrackingApi`
   - Binding: `https` on port `443`
   - SSL certificate: Select your certificate

4. Copy published files to `C:\inetpub\TrackingApi`

#### Step 4: Configure SSL Certificate
```powershell
# Using Let's Encrypt (win-acme)
# Download from: https://www.win-acme.com/

# Run win-acme.exe and follow prompts
# Or use existing certificate in IIS
```

#### Step 5: Update Configuration
Edit `appsettings.json`:
```json
{
  "AllowedHosts": "yourdomain.com",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

### Option 2: Linux with Kestrel + Nginx

#### Step 1: Publish Application
```bash
cd Backend/TrackingApi
dotnet publish -c Release -o ./publish
```

#### Step 2: Deploy to Server
```bash
# Copy files to server
scp -r ./publish user@yourserver:/var/www/trackingapi

# SSH to server
ssh user@yourserver

# Install .NET Runtime
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0 --runtime aspnetcore
```

#### Step 3: Create Systemd Service
Create `/etc/systemd/system/trackingapi.service`:
```ini
[Unit]
Description=Tracking API ASP.NET Core App
After=network.target

[Service]
WorkingDirectory=/var/www/trackingapi
ExecStart=/usr/bin/dotnet /var/www/trackingapi/TrackingApi.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=trackingapi
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
```

Enable and start:
```bash
sudo systemctl enable trackingapi
sudo systemctl start trackingapi
sudo systemctl status trackingapi
```

#### Step 4: Configure Nginx
Create `/etc/nginx/sites-available/trackingapi`:
```nginx
server {
    listen 80;
    server_name api.yourdomain.com;
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl http2;
    server_name api.yourdomain.com;

    ssl_certificate /etc/letsencrypt/live/api.yourdomain.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/api.yourdomain.com/privkey.pem;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

Enable site:
```bash
sudo ln -s /etc/nginx/sites-available/trackingapi /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

#### Step 5: Install SSL Certificate (Let's Encrypt)
```bash
sudo apt update
sudo apt install certbot python3-certbot-nginx
sudo certbot --nginx -d api.yourdomain.com
```

---

### Option 3: Docker Deployment

#### Step 1: Create Dockerfile
Create `Backend/TrackingApi/Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TrackingApi.csproj", "./"]
RUN dotnet restore "TrackingApi.csproj"
COPY . .
RUN dotnet build "TrackingApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TrackingApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrackingApi.dll"]
```

#### Step 2: Create docker-compose.yml
```yaml
version: '3.8'

services:
  trackingapi:
    build:
      context: ./Backend/TrackingApi
      dockerfile: Dockerfile
    ports:
      - "5000:5000"
      - "5001:5001"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=https://+:5001;http://+:5000
      - ASPNETCORE_Kestrel__Certificates__Default__Path=/https/certificate.pfx
      - ASPNETCORE_Kestrel__Certificates__Default__Password=YourPassword
    volumes:
      - ./certificates:/https:ro
    restart: unless-stopped
```

#### Step 3: Deploy
```bash
docker-compose up -d
```

---

## 🌐 Frontend Deployment

### Option 1: Static Web Hosting (Recommended)

#### Azure Static Web Apps
```bash
# Install Azure Static Web Apps CLI
npm install -g @azure/static-web-apps-cli

# Deploy
cd Frontend
az staticwebapp deploy --name trackingapp --resource-group mygroup
```

#### AWS S3 + CloudFront
```bash
# Create S3 bucket
aws s3 mb s3://tracking-frontend

# Upload files
aws s3 sync ./Frontend s3://tracking-frontend --acl public-read

# Configure CloudFront for HTTPS
```

#### Netlify
```bash
# Install Netlify CLI
npm install -g netlify-cli

# Deploy
cd Frontend
netlify deploy --prod
```

### Option 2: Traditional Web Server

#### IIS (Windows)
1. Create new website in IIS
2. Set physical path to `Frontend` folder
3. Configure HTTPS binding
4. Enable static content in IIS features

#### Nginx (Linux)
Create `/etc/nginx/sites-available/tracking-frontend`:
```nginx
server {
    listen 80;
    server_name yourdomain.com;
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl http2;
    server_name yourdomain.com;
    root /var/www/tracking-frontend;
    index dashboard.html;

    ssl_certificate /etc/letsencrypt/live/yourdomain.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/yourdomain.com/privkey.pem;

    location / {
        try_files $uri $uri/ =404;
    }

    location /share {
        try_files /share.html =404;
    }

    # Security headers
    add_header X-Frame-Options "SAMEORIGIN" always;
    add_header X-Content-Type-Options "nosniff" always;
    add_header X-XSS-Protection "1; mode=block" always;
    add_header Referrer-Policy "no-referrer-when-downgrade" always;
    add_header Content-Security-Policy "default-src 'self' https://api.yourdomain.com; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline';" always;
}
```

---

## 🔧 Configuration Updates

### Update API URLs
In `Frontend/tracking.js` and `Frontend/dashboard.html`:
```javascript
// Change from:
const API_BASE_URL = 'https://localhost:5000/api';

// To:
const API_BASE_URL = 'https://api.yourdomain.com/api';
```

### Update CORS Policy
In `Backend/TrackingApi/Program.cs`:
```csharp
policy.WithOrigins(
    "https://yourdomain.com",
    "https://www.yourdomain.com"
)
```

---

## 🔐 SSL Certificate Setup

### Let's Encrypt (Free)

#### For Windows (IIS)
```powershell
# Using win-acme
win-acme.exe

# Select:
# - Create certificate with advanced options
# - IIS binding
# - Your website
# - Automatic renewal
```

#### For Linux (Nginx)
```bash
sudo certbot --nginx -d yourdomain.com -d api.yourdomain.com
```

### Commercial Certificate
1. Generate CSR
2. Purchase certificate from CA
3. Install certificate:
   - **IIS**: Import in certificate store, bind to site
   - **Nginx**: Copy .crt and .key files, reference in config

---

## 📊 Performance Optimization

### 1. Enable Response Compression
Add to `Program.cs`:
```csharp
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

app.UseResponseCompression();
```

### 2. Add Response Caching
```csharp
builder.Services.AddResponseCaching();
app.UseResponseCaching();
```

### 3. Configure Kestrel Limits
```csharp
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 10 * 1024 * 1024; // 10MB
    options.Limits.MaxConcurrentConnections = 100;
});
```

---

## 🔍 Monitoring & Logging

### Application Insights (Azure)
```csharp
// Add NuGet: Microsoft.ApplicationInsights.AspNetCore
builder.Services.AddApplicationInsightsTelemetry();
```

### Seq (Self-hosted)
```csharp
// Add NuGet: Serilog.Sinks.Seq
Log.Logger = new LoggerConfiguration()
    .WriteTo.Seq("http://localhost:5341")
    .CreateLogger();
```

### File Logging
```csharp
// Add NuGet: Serilog.Sinks.File
builder.Host.UseSerilog((context, config) =>
{
    config.WriteTo.File("logs/trackingapi-.txt", rollingInterval: RollingInterval.Day);
});
```

---

## ✅ Post-Deployment Checklist

- [ ] API accessible via HTTPS only
- [ ] Frontend accessible via HTTPS only
- [ ] CORS configured correctly
- [ ] SSL certificates valid and auto-renewing
- [ ] API endpoints responding correctly
- [ ] Session creation working
- [ ] Location tracking functional
- [ ] Media permissions requesting properly
- [ ] Logging configured and working
- [ ] Error handling tested
- [ ] Performance acceptable under load
- [ ] Security headers configured
- [ ] Monitoring/alerting set up
- [ ] Backup strategy implemented
- [ ] Documentation updated with production URLs

---

## 🆘 Troubleshooting

### API Not Accessible
```bash
# Check if service is running
sudo systemctl status trackingapi

# Check logs
sudo journalctl -u trackingapi -f

# Check firewall
sudo ufw status
sudo ufw allow 443/tcp
```

### CORS Errors
- Verify origin in `Program.cs` matches frontend URL exactly
- Ensure `UseCors()` is called before `UseAuthorization()`
- Check browser console for specific CORS error

### SSL Certificate Issues
```bash
# Check certificate expiry
openssl x509 -in /etc/letsencrypt/live/yourdomain.com/cert.pem -noout -dates

# Renew Let's Encrypt
sudo certbot renew
```

### Permission Errors
- Ensure HTTPS is used (geolocation/media require secure context)
- Check browser console for permission denial reasons
- Verify domain is not blocked in browser settings

---

**Ready for Production!** 🎉

For support and updates, see [SECURITY.md](SECURITY.md) and [README.md](README.md).
