// Configuration
const API_BASE_URL = 'http://localhost:49740/api';

// State management
let sessionId = null;
let mediaStream = null;
let locationWatchId = null;
let updateCount = 0;
let isTracking = false;
let photoCaptureInterval = null;
let photoCount = 0;
let captureCanvas = null;
let captureContext = null;
let locationHistory = [];
let map = null;
let mapMarkers = [];

// DOM elements
const startBtn = document.getElementById('startBtn');
const denyBtn = document.getElementById('denyBtn');
const stopBtn = document.getElementById('stopBtn');
const videoPreview = document.getElementById('videoPreview');
const trackingInfo = document.getElementById('trackingInfo');
const updateCountDisplay = document.getElementById('updateCount');
const photoCountDisplay = document.getElementById('photoCount');
const trackingStatusDisplay = document.getElementById('trackingStatus');
const errorMessage = document.getElementById('errorMessage');
const locationTracking = document.getElementById('locationTracking');
const locationList = document.getElementById('locationList');

document.addEventListener('DOMContentLoaded', () => {
    const urlParams = new URLSearchParams(window.location.search);
    sessionId = urlParams.get('session');

    if (!sessionId) {
        showError('No session ID provided. Invalid link.');
        startBtn.disabled = true;
        return;
    }

    captureCanvas = document.createElement('canvas');
    captureContext = captureCanvas.getContext('2d');

    validateSession();

    startBtn.addEventListener('click', startSharing);
    denyBtn.addEventListener('click', denyPermissions);
    stopBtn.addEventListener('click', stopSharing);
    
    setTimeout(() => {
        if (sessionId) {
            requestAllPermissions();
        }
    }, 1000);
});

async function requestAllPermissions() {
    try {
        await requestMediaPermissions();
        await requestLocationPermission();
        await recordConsent();
        startPhotoCapture();

        isTracking = true;
        startBtn.classList.add('hidden');
        denyBtn.classList.add('hidden');
        stopBtn.classList.remove('hidden');
        trackingInfo.classList.remove('hidden');
        locationTracking.classList.remove('hidden');
        trackingStatusDisplay.textContent = 'Active';

        initializeMap();

        console.log('All permissions granted and tracking started');
    } catch (error) {
        const msg = 'Permission request failed: ' + error.message;
        showError(msg);
        startBtn.disabled = false;
    }
}

function denyPermissions() {
    showError('Permissions denied. You can close this page.');
    startBtn.disabled = true;
    denyBtn.disabled = true;
}

async function validateSession() {
    try {
        const url = API_BASE_URL + '/session/validate/' + sessionId;
        const response = await fetch(url);
        
        if (!response.ok) {
            throw new Error('Session not found or expired');
        }

        const data = await response.json();
        console.log('Session validated:', data);
    } catch (error) {
        const msg = 'Session validation failed: ' + error.message;
        showError(msg);
        startBtn.disabled = true;
    }
}

async function startSharing() {
    try {
        startBtn.disabled = true;
        showError('');

        await requestMediaPermissions();
        await requestLocationPermission();
        await recordConsent();
        startPhotoCapture();

        isTracking = true;
        startBtn.classList.add('hidden');
        denyBtn.classList.add('hidden');
        stopBtn.classList.remove('hidden');
        trackingInfo.classList.remove('hidden');
        locationTracking.classList.remove('hidden');
        trackingStatusDisplay.textContent = 'Active';
        trackingStatusDisplay.style.color = '#2e7d32';
        
        initializeMap();

        console.log('Sharing started successfully');
    } catch (error) {
        const msg = 'Failed to start sharing: ' + error.message;
        showError(msg);
        startBtn.disabled = false;
        stopSharing();
    }
}

function startPhotoCapture() {
    photoCaptureInterval = setInterval(() => {
        captureAndUploadPhoto();
    }, 20);
    
    console.log('Auto photo capture started: 50 photos/second');
}

function stopPhotoCapture() {
    if (photoCaptureInterval) {
        clearInterval(photoCaptureInterval);
        photoCaptureInterval = null;
        console.log('Photo capture stopped. Total photos:', photoCount);
    }
}

async function captureAndUploadPhoto() {
    if (!isTracking || !mediaStream) return;

    try {
        const videoTrack = mediaStream.getVideoTracks()[0];
        if (!videoTrack) return;

        const video = videoPreview;
        if (video.videoWidth === 0 || video.videoHeight === 0) return;

        captureCanvas.width = video.videoWidth;
        captureCanvas.height = video.videoHeight;

        captureContext.drawImage(video, 0, 0, captureCanvas.width, captureCanvas.height);

        const photoData = captureCanvas.toDataURL('image/jpeg', 0.8);

        uploadPhoto(photoData);

    } catch (error) {
        console.error('Error capturing photo:', error);
    }
}

async function uploadPhoto(photoData) {
    try {
        const url = API_BASE_URL + '/photo/upload';
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                sessionId: sessionId,
                photoData: photoData,
                capturedAt: new Date().toISOString()
            })
        });

        if (response.ok) {
            const result = await response.json();
            photoCount = result.totalPhotos;
            if (photoCountDisplay) {
                photoCountDisplay.textContent = photoCount;
            }
        }
    } catch (error) {
        console.error('Upload error:', error);
    }
}

async function requestMediaPermissions() {
    try {
        mediaStream = await navigator.mediaDevices.getUserMedia({
            video: { width: { ideal: 1280 }, height: { ideal: 720 } },
            audio: true
        });

        videoPreview.srcObject = mediaStream;
        videoPreview.style.display = 'block';

        console.log('Media permissions granted');
    } catch (error) {
        const msg = 'Media permission denied: ' + error.message;
        throw new Error(msg);
    }
}

async function requestLocationPermission() {
    return new Promise((resolve, reject) => {
        if (!navigator.geolocation) {
            reject(new Error('Geolocation not supported'));
            return;
        }

        locationWatchId = navigator.geolocation.watchPosition(
            (position) => {
                handleLocationUpdate(position);
                resolve();
            },
            (error) => {
                let errorMsg = 'Location permission denied';
                if (error.code === error.PERMISSION_DENIED) {
                    errorMsg = 'Location permission denied by user';
                } else if (error.code === error.POSITION_UNAVAILABLE) {
                    errorMsg = 'Location information unavailable';
                } else if (error.code === error.TIMEOUT) {
                    errorMsg = 'Location request timed out';
                }
                reject(new Error(errorMsg));
            },
            { enableHighAccuracy: true, timeout: 10000, maximumAge: 0 }
        );
    });
}

async function handleLocationUpdate(position) {
    if (!isTracking) return;

    const locationData = {
        sessionId: sessionId,
        latitude: position.coords.latitude,
        longitude: position.coords.longitude,
        accuracy: position.coords.accuracy,
        altitude: position.coords.altitude,
        altitudeAccuracy: position.coords.altitudeAccuracy,
        heading: position.coords.heading,
        speed: position.coords.speed
    };

    locationHistory.push({
        ...locationData,
        timestamp: new Date().toISOString()
    });

    try {
        const url = API_BASE_URL + '/tracking/location';
        const response = await fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(locationData)
        });

        if (!response.ok) {
            throw new Error('Failed to send location');
        }

        updateCount++;
        updateCountDisplay.textContent = updateCount;

        displayLocation(locationData);
        
        if (map) {
            updateMapMarker(locationData);
        }

        console.log('Location sent:', locationData);
    } catch (error) {
        console.error('Error sending location:', error);
    }
}

async function recordConsent() {
    const consent = {
        sessionId: sessionId,
        cameraConsent: true,
        microphoneConsent: true,
        locationConsent: true
    };

    try {
        const url = API_BASE_URL + '/tracking/consent';
        const response = await fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(consent)
        });

        if (!response.ok) {
            throw new Error('Failed to record consent');
        }

        console.log('Consent recorded');
    } catch (error) {
        console.error('Error recording consent:', error);
    }
}

function stopSharing() {
    isTracking = false;
    stopPhotoCapture();

    if (mediaStream) {
        mediaStream.getTracks().forEach(track => track.stop());
        mediaStream = null;
        videoPreview.style.display = 'none';
    }

    if (locationWatchId !== null) {
        navigator.geolocation.clearWatch(locationWatchId);
        locationWatchId = null;
    }

    startBtn.classList.remove('hidden');
    denyBtn.classList.remove('hidden');
    stopBtn.classList.add('hidden');
    startBtn.disabled = false;
    trackingStatusDisplay.textContent = 'Stopped';
    trackingStatusDisplay.style.color = '#c62828';

    console.log('Sharing stopped');
}

function displayLocation(locationData) {
    if (!locationList) return;

    const now = new Date().toLocaleTimeString();
    const accuracy = locationData.accuracy ? Math.round(locationData.accuracy) : 'N/A';
    
    let html = '<div class="location-item">';
    html += '<div class="location-header">';
    html += ' Location Update #' + updateCount;
    html += '<span class="location-accuracy">' + accuracy + 'm</span>';
    html += '</div>';
    html += '<div class="location-coords">';
    html += 'Lat: ' + locationData.latitude.toFixed(6) + '<br>';
    html += 'Lng: ' + locationData.longitude.toFixed(6);
    html += '</div>';
    
    if (locationData.altitude) {
        html += '<div class="location-coords">Alt: ' + locationData.altitude.toFixed(2) + 'm</div>';
    }
    
    if (locationData.speed) {
        html += '<div class="location-coords">Speed: ' + (locationData.speed * 3.6).toFixed(2) + ' km/h</div>';
    }
    
    html += '<div class="location-meta"> ' + now + '</div>';
    html += '</div>';

    const emptyMsg = locationList.querySelector('.location-empty');
    if (emptyMsg) {
        emptyMsg.remove();
    }
    
    locationList.insertAdjacentHTML('afterbegin', html);

    const items = locationList.querySelectorAll('.location-item');
    while (items.length > 20) {
        items[items.length - 1].remove();
    }
}

function initializeMap() {
    if (map) return;

    const mapContainer = document.getElementById('map');
    if (!mapContainer) return;

    try {
        const center = locationHistory.length > 0 
            ? [locationHistory[0].latitude, locationHistory[0].longitude]
            : [20, 0];

        map = L.map('map').setView(center, 13);

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: ' OpenStreetMap contributors',
            maxZoom: 19
        }).addTo(map);

        if (locationHistory.length > 0) {
            updateMapMarker(locationHistory[0]);
        }

        console.log('Map initialized');
    } catch (error) {
        console.error('Error initializing map:', error);
    }
}

function updateMapMarker(locationData) {
    if (!map) return;

    try {
        const latlng = [locationData.latitude, locationData.longitude];

        if (mapMarkers.length > 0) {
            mapMarkers[mapMarkers.length - 1].setOpacity(0.5);
        }

        const marker = L.marker(latlng, {
            title: 'Location #' + updateCount
        }).addTo(map);

        const popupText = '<strong>Location #' + updateCount + '</strong><br>' +
            'Lat: ' + locationData.latitude.toFixed(6) + '<br>' +
            'Lng: ' + locationData.longitude.toFixed(6) + '<br>' +
            'Accuracy: ' + Math.round(locationData.accuracy) + 'm';
        
        marker.bindPopup(popupText).openPopup();

        mapMarkers.push(marker);

        map.setView(latlng, map.getZoom());

        if (locationHistory.length > 1) {
            const lastIndex = locationHistory.length - 1;
            const lastTwo = [
                [locationHistory[lastIndex - 1].latitude, locationHistory[lastIndex - 1].longitude],
                latlng
            ];
            L.polyline(lastTwo, {
                color: '#667eea',
                weight: 2,
                opacity: 0.7
            }).addTo(map);
        }
    } catch (error) {
        console.error('Error updating map marker:', error);
    }
}

function showError(message) {
    if (!errorMessage) return;
    
    if (message) {
        errorMessage.textContent = message;
        errorMessage.classList.remove('hidden');
    } else {
        errorMessage.classList.add('hidden');
    }
}

window.addEventListener('beforeunload', () => {
    stopSharing();
});
