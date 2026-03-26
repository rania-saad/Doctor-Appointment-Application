# Doctor Appointment Booking System - API Documentation

## Table of Contents
- [Overview](#overview)
- [Getting Started](#getting-started)
- [Authentication](#authentication)
- [API Endpoints](#api-endpoints)
- [Error Handling](#error-handling)
- [Rate Limiting](#rate-limiting)
- [Security](#security)

---

## Overview

This is a comprehensive Doctor Appointment Booking System API built with ASP.NET Core, featuring JWT authentication, role-based authorization, and Google OAuth integration.

### Technology Stack
- **Framework**: ASP.NET Core 9.0
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT Bearer + Google OAuth 2.0
- **API Documentation**: Swagger/OpenAPI

### Base URL
```
Development: https://localhost:7XXX
Production: https://api.yourdomain.com
```

---

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
```bash
git clone <repository-url>
cd DoctorAppointment
```

2. **Update Connection String**
Edit `appsettings.json` in the API project:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=DoctorAppointment;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

3. **Configure JWT Settings**
```json
{
  "Jwt": {
    "Key": "your-super-secret-key-min-32-characters-long",
    "Issuer": "DoctorAppointmentAPI",
    "Audience": "DoctorAppointmentClient",
    "AccessTokenExpirationMinutes": "60",
    "RefreshTokenExpirationDays": "7"
  }
}
```

4. **Configure Google OAuth** (Optional)
```json
{
  "Google": {
    "ClientId": "your-google-client-id.apps.googleusercontent.com",
    "ClientSecret": "your-google-client-secret"
  }
}
```

5. **Run Migrations**
```bash
dotnet ef database update --project DoctorAppointment.Infrastructure --startup-project DoctorAppointment.API
```

6. **Run the Application**
```bash
dotnet run --project DoctorAppointment.API
```

The API will be available at `https://localhost:7XXX` and Swagger UI at `https://localhost:7XXX/swagger`

---

## Authentication

### Authentication Flow

This API uses **JWT Bearer Token** authentication with **Refresh Token** rotation for enhanced security.

#### Token Types

1. **Access Token**
   - Short-lived (default: 60 minutes)
   - Used for API authentication
   - Sent in Authorization header
   - Contains user claims (ID, email, roles)

2. **Refresh Token**
   - Long-lived (default: 7 days)
   - Used to obtain new access tokens
   - Stored in HTTP-only cookie (secure)
   - One-time use (rotation on refresh)

### User Roles

| Role | Description |
|------|-------------|
| **Patient** | Regular users booking appointments |
| **Doctor** | Medical professionals |
| **Admin** | System administrators |
| **Helper** | Support staff |

---

## API Endpoints

### 🔐 Authentication Endpoints

#### 1. Register New User

**Endpoint**: `POST /api/account/register`

**Description**: Creates a new user account and returns authentication tokens.

**Request Body**:
```json
{
  "name": "John Doe",
  "email": "john.doe@example.com",
  "mobileNumber": "+1234567890",
  "password": "SecurePass@123",
  "confirmPassword": "SecurePass@123",
  "userType": "Patient",
  "birthdate": "1990-01-15",
  "profilePhoto": "https://example.com/photo.jpg",
  "latitude": 30.0444,
  "longitude": 31.2357
}
```

**Field Validations**:
- `name`: Required, minimum 3 characters
- `email`: Required, valid email format
- `mobileNumber`: Required, valid phone format
- `password`: Required, minimum 8 characters, must contain:
  - At least 1 uppercase letter
  - At least 1 lowercase letter
  - At least 1 digit
  - At least 1 special character
- `confirmPassword`: Must match password
- `userType`: Required, one of: "Patient", "Doctor", "Admin", "Helper"
- `birthdate`: Optional, date format
- `profilePhoto`: Optional, URL
- `latitude/longitude`: Optional, coordinates

**Success Response** (200 OK):
```json
{
  "success": true,
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "base64-encoded-refresh-token",
  "accessTokenExpiration": "2024-01-15T14:30:00Z",
  "refreshTokenExpiration": "2024-01-22T13:30:00Z",
  "user": {
    "id": "123",
    "email": "john.doe@example.com",
    "name": "John Doe",
    "mobileNumber": "+1234567890",
    "profilePhoto": "https://example.com/photo.jpg",
    "userType": "Patient",
    "isActive": true,
    "emailConfirmed": false,
    "roles": ["Patient"]
  },
  "message": "Registration successful. Please check your email to confirm your account."
}
```

**Error Response** (400 Bad Request):
```json
{
  "message": "User with this email already exists"
}
```

**Cookie Set**: `refreshToken` (HTTP-only, Secure, SameSite=Strict, 7 days)

---

#### 2. Login

**Endpoint**: `POST /api/account/login`

**Description**: Authenticates a user and returns tokens.

**Request Body**:
```json
{
  "email": "john.doe@example.com",
  "password": "SecurePass@123",
  "rememberMe": true,
  "deviceInfo": "Chrome on Windows 11"
}
```

**Field Validations**:
- `email`: Required, valid email
- `password`: Required
- `rememberMe`: Optional, boolean (default: false)
- `deviceInfo`: Optional, string

**Success Response** (200 OK):
```json
{
  "success": true,
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "base64-encoded-refresh-token",
  "accessTokenExpiration": "2024-01-15T14:30:00Z",
  "refreshTokenExpiration": "2024-01-22T13:30:00Z",
  "user": {
    "id": "123",
    "email": "john.doe@example.com",
    "name": "John Doe",
    "mobileNumber": "+1234567890",
    "profilePhoto": "https://example.com/photo.jpg",
    "userType": "Patient",
    "isActive": true,
    "emailConfirmed": true,
    "roles": ["Patient"]
  },
  "message": "Login successful"
}
```

**Error Responses**:

- **401 Unauthorized** (Invalid credentials):
```json
{
  "message": "Invalid email or password"
}
```

- **401 Unauthorized** (Account locked):
```json
{
  "message": "Account is locked due to multiple failed attempts"
}
```

**Notes**:
- After 5 failed login attempts, the account is locked for 15 minutes
- IP address is logged for security auditing

---

#### 3. Google OAuth Login

**Endpoint**: `POST /api/account/google-login`

**Description**: Authenticates a user using Google OAuth 2.0.

**Request Body**:
```json
{
  "idToken": "google-id-token-from-client",
  "deviceInfo": "Chrome on Windows 11"
}
```

**Success Response** (200 OK):
```json
{
  "success": true,
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "base64-encoded-refresh-token",
  "accessTokenExpiration": "2024-01-15T14:30:00Z",
  "refreshTokenExpiration": "2024-01-22T13:30:00Z",
  "user": {
    "id": "123",
    "email": "john.doe@gmail.com",
    "name": "John Doe",
    "profilePhoto": "https://lh3.googleusercontent.com/...",
    "userType": "Patient",
    "isActive": true,
    "emailConfirmed": true,
    "roles": ["Patient"]
  },
  "message": "Google login successful"
}
```

**Error Response** (401 Unauthorized):
```json
{
  "message": "Invalid Google token"
}
```

**Frontend Implementation**:

```javascript
// Using Google Sign-In library
google.accounts.id.initialize({
  client_id: 'YOUR_GOOGLE_CLIENT_ID',
  callback: handleGoogleResponse
});

async function handleGoogleResponse(response) {
  const result = await fetch('/api/account/google-login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      idToken: response.credential,
      deviceInfo: navigator.userAgent
    })
  });
  
  const data = await result.json();
  if (data.success) {
    localStorage.setItem('accessToken', data.accessToken);
    // Refresh token is automatically stored in HTTP-only cookie
  }
}
```

---

#### 4. Refresh Access Token

**Endpoint**: `POST /api/account/refresh-token`

**Description**: Obtains a new access token using a refresh token.

**Request Body** (Optional - can use cookie instead):
```json
{
  "refreshToken": "base64-encoded-refresh-token"
}
```

**Note**: If no body is provided, the refresh token is read from the `refreshToken` cookie.

**Success Response** (200 OK):
```json
{
  "success": true,
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "new-base64-encoded-refresh-token",
  "accessTokenExpiration": "2024-01-15T15:30:00Z",
  "refreshTokenExpiration": "2024-01-22T14:30:00Z",
  "user": {
    "id": "123",
    "email": "john.doe@example.com",
    "name": "John Doe",
    "userType": "Patient",
    "roles": ["Patient"]
  },
  "message": "Token refreshed successfully"
}
```

**Error Response** (401 Unauthorized):
```json
{
  "message": "Invalid refresh token"
}
```

**Frontend Implementation**:

```javascript
async function refreshAccessToken() {
  try {
    const response = await fetch('/api/account/refresh-token', {
      method: 'POST',
      credentials: 'include' // Important: Include cookies
    });
    
    if (response.ok) {
      const data = await response.json();
      localStorage.setItem('accessToken', data.accessToken);
      return data.accessToken;
    } else {
      // Refresh failed, redirect to login
      window.location.href = '/login';
    }
  } catch (error) {
    console.error('Token refresh failed:', error);
    window.location.href = '/login';
  }
}
```

---

#### 5. Revoke Refresh Token

**Endpoint**: `POST /api/account/revoke-token`

**Description**: Invalidates a refresh token (for logout or security purposes).

**Authentication**: Required (Bearer token)

**Request Body** (Optional):
```json
{
  "refreshToken": "base64-encoded-refresh-token"
}
```

**Success Response** (200 OK):
```json
{
  "message": "Token revoked successfully"
}
```

**Error Response** (400 Bad Request):
```json
{
  "message": "Invalid refresh token"
}
```

---

#### 6. Logout

**Endpoint**: `POST /api/account/logout`

**Description**: Logs out the user by revoking the refresh token and clearing cookies.

**Authentication**: Required (Bearer token)

**Request**: No body required

**Success Response** (200 OK):
```json
{
  "message": "Logged out successfully"
}
```

**Frontend Implementation**:

```javascript
async function logout() {
  try {
    await fetch('/api/account/logout', {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${localStorage.getItem('accessToken')}`
      },
      credentials: 'include'
    });
    
    // Clear local storage
    localStorage.removeItem('accessToken');
    
    // Redirect to login
    window.location.href = '/login';
  } catch (error) {
    console.error('Logout failed:', error);
  }
}
```

---

#### 7. Get Current User

**Endpoint**: `GET /api/account/me`

**Description**: Retrieves the currently authenticated user's information.

**Authentication**: Required (Bearer token)

**Request**: No body required

**Success Response** (200 OK):
```json
{
  "id": "123",
  "email": "john.doe@example.com",
  "name": "John Doe",
  "mobileNumber": "+1234567890",
  "profilePhoto": "https://example.com/photo.jpg",
  "userType": "Patient",
  "isActive": true,
  "emailConfirmed": true,
  "roles": ["Patient"]
}
```

**Error Response** (401 Unauthorized):
```json
{
  "message": "User not authenticated"
}
```

---

#### 8. Validate Token

**Endpoint**: `GET /api/account/validate-token`

**Description**: Validates the current access token and returns user info.

**Authentication**: Required (Bearer token)

**Success Response** (200 OK):
```json
{
  "valid": true,
  "userId": "123",
  "email": "john.doe@example.com",
  "roles": ["Patient"]
}
```

**Error Response** (401 Unauthorized):
```json
{
  "message": "Invalid or expired token"
}
```

---

## Frontend Integration Guide

### 1. Authentication State Management

```javascript
// auth.service.js

class AuthService {
  constructor() {
    this.API_BASE_URL = 'https://localhost:7XXX/api';
    this.accessToken = null;
  }

  // Register
  async register(userData) {
    const response = await fetch(`${this.API_BASE_URL}/account/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      credentials: 'include',
      body: JSON.stringify(userData)
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message);
    }

    const data = await response.json();
    this.setAccessToken(data.accessToken);
    return data;
  }

  // Login
  async login(email, password, rememberMe = false) {
    const response = await fetch(`${this.API_BASE_URL}/account/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      credentials: 'include',
      body: JSON.stringify({
        email,
        password,
        rememberMe,
        deviceInfo: navigator.userAgent
      })
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message);
    }

    const data = await response.json();
    this.setAccessToken(data.accessToken);
    return data;
  }

  // Logout
  async logout() {
    try {
      await fetch(`${this.API_BASE_URL}/account/logout`, {
        method: 'POST',
        headers: this.getAuthHeaders(),
        credentials: 'include'
      });
    } finally {
      this.clearAccessToken();
    }
  }

  // Refresh token
  async refreshToken() {
    const response = await fetch(`${this.API_BASE_URL}/account/refresh-token`, {
      method: 'POST',
      credentials: 'include'
    });

    if (!response.ok) {
      this.clearAccessToken();
      throw new Error('Token refresh failed');
    }

    const data = await response.json();
    this.setAccessToken(data.accessToken);
    return data.accessToken;
  }

  // Get current user
  async getCurrentUser() {
    const response = await fetch(`${this.API_BASE_URL}/account/me`, {
      headers: this.getAuthHeaders(),
      credentials: 'include'
    });

    if (!response.ok) {
      throw new Error('Failed to get user');
    }

    return await response.json();
  }

  // Helper methods
  setAccessToken(token) {
    this.accessToken = token;
    localStorage.setItem('accessToken', token);
  }

  getAccessToken() {
    if (!this.accessToken) {
      this.accessToken = localStorage.getItem('accessToken');
    }
    return this.accessToken;
  }

  clearAccessToken() {
    this.accessToken = null;
    localStorage.removeItem('accessToken');
  }

  getAuthHeaders() {
    const token = this.getAccessToken();
    return {
      'Content-Type': 'application/json',
      'Authorization': token ? `Bearer ${token}` : ''
    };
  }

  isAuthenticated() {
    return !!this.getAccessToken();
  }
}

export default new AuthService();
```

### 2. HTTP Interceptor (for automatic token refresh)

```javascript
// http.interceptor.js

import authService from './auth.service';

async function makeAuthenticatedRequest(url, options = {}) {
  // Add authorization header
  options.headers = {
    ...options.headers,
    ...authService.getAuthHeaders()
  };
  options.credentials = 'include';

  let response = await fetch(url, options);

  // If token expired, try to refresh
  if (response.status === 401) {
    const tokenExpired = response.headers.get('Token-Expired') === 'true';
    
    if (tokenExpired) {
      try {
        // Refresh token
        await authService.refreshToken();
        
        // Retry original request with new token
        options.headers = {
          ...options.headers,
          ...authService.getAuthHeaders()
        };
        response = await fetch(url, options);
      } catch (error) {
        // Refresh failed, redirect to login
        authService.clearAccessToken();
        window.location.href = '/login';
        throw new Error('Session expired');
      }
    }
  }

  return response;
}

export { makeAuthenticatedRequest };
```

### 3. React Example

```jsx
// App.jsx
import React, { useState, useEffect } from 'react';
import authService from './services/auth.service';

function App() {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Check authentication on mount
    if (authService.isAuthenticated()) {
      authService.getCurrentUser()
        .then(setUser)
        .catch(() => authService.clearAccessToken())
        .finally(() => setLoading(false));
    } else {
      setLoading(false);
    }
  }, []);

  const handleLogin = async (email, password) => {
    try {
      const result = await authService.login(email, password);
      setUser(result.user);
    } catch (error) {
      alert(error.message);
    }
  };

  const handleLogout = async () => {
    await authService.logout();
    setUser(null);
  };

  if (loading) return <div>Loading...</div>;

  return (
    <div>
      {user ? (
        <div>
          <h1>Welcome, {user.name}!</h1>
          <button onClick={handleLogout}>Logout</button>
        </div>
      ) : (
        <LoginForm onLogin={handleLogin} />
      )}
    </div>
  );
}

// LoginForm.jsx
function LoginForm({ onLogin }) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    await onLogin(email, password);
  };

  return (
    <form onSubmit={handleSubmit}>
      <input
        type="email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        placeholder="Email"
        required
      />
      <input
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        placeholder="Password"
        required
      />
      <button type="submit">Login</button>
    </form>
  );
}
```

### 4. Axios Configuration Example

```javascript
// axios.config.js
import axios from 'axios';
import authService from './auth.service';

const apiClient = axios.create({
  baseURL: 'https://localhost:7XXX/api',
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json'
  }
});

// Request interceptor
apiClient.interceptors.request.use(
  (config) => {
    const token = authService.getAccessToken();
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Response interceptor
apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;

    // If token expired and we haven't retried yet
    if (error.response?.status === 401 && 
        error.response?.headers['token-expired'] === 'true' &&
        !originalRequest._retry) {
      
      originalRequest._retry = true;

      try {
        // Refresh token
        const newToken = await authService.refreshToken();
        
        // Update header and retry
        originalRequest.headers.Authorization = `Bearer ${newToken}`;
        return apiClient(originalRequest);
      } catch (refreshError) {
        // Refresh failed, redirect to login
        authService.clearAccessToken();
        window.location.href = '/login';
        return Promise.reject(refreshError);
      }
    }

    return Promise.reject(error);
  }
);

export default apiClient;
```

---

## Error Handling

### Standard Error Response Format

```json
{
  "message": "Error description here"
}
```

### HTTP Status Codes

| Code | Meaning | Common Scenarios |
|------|---------|------------------|
| 200 | OK | Request successful |
| 400 | Bad Request | Validation errors, invalid input |
| 401 | Unauthorized | Invalid/expired token, login failed |
| 403 | Forbidden | Insufficient permissions |
| 404 | Not Found | Resource doesn't exist |
| 429 | Too Many Requests | Rate limit exceeded |
| 500 | Internal Server Error | Server-side error |

### Validation Errors

When validation fails, the response includes details:

```json
{
  "errors": {
    "Email": ["The Email field is not a valid e-mail address."],
    "Password": ["Password must be at least 8 characters long."]
  }
}
```

---

## Rate Limiting

The API implements rate limiting to prevent abuse:

### Limits by Endpoint

| Endpoint | Limit | Window |
|----------|-------|--------|
| `/api/account/login` | 5 requests | 5 minutes |
| `/api/account/register` | 3 requests | 10 minutes |
| `/api/account/refresh-token` | 10 requests | 5 minutes |
| POST/PUT/DELETE requests | 50 requests | 1 minute |
| GET requests | 200 requests | 1 minute |

### Rate Limit Headers

Responses include rate limit information:

```
X-RateLimit-Limit: 5
X-RateLimit-Remaining: 3
X-RateLimit-Reset: 1642521600
```

### Rate Limit Exceeded Response

**Status**: 429 Too Many Requests

```json
{
  "error": "Rate limit exceeded",
  "message": "Too many requests. Please try again later.",
  "retryAfter": 300
}
```

---

## Security

### Best Practices

1. **Always use HTTPS** in production
2. **Store access tokens in memory** (not localStorage for sensitive apps)
3. **Store refresh tokens in HTTP-only cookies** (handled automatically)
4. **Implement token refresh** before access token expires
5. **Clear tokens on logout**
6. **Validate tokens** on sensitive operations

### CORS Configuration

The API is configured to accept requests from:
- `https://localhost:52442`
- `http://localhost:52442`

For production, update CORS policy in backend configuration.

### Security Headers

All responses include security headers:
- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `X-XSS-Protection: 1; mode=block`
- `Strict-Transport-Security: max-age=31536000`

---

## Testing with Postman

### Setup

1. **Import Environment**:
```json
{
  "name": "Doctor Appointment API",
  "values": [
    {
      "key": "baseUrl",
      "value": "https://localhost:7XXX",
      "enabled": true
    },
    {
      "key": "accessToken",
      "value": "",
      "enabled": true
    }
  ]
}
```

2. **Set Authorization**: Use Bearer Token with `{{accessToken}}`

3. **Test Sequence**:
   - Register → Save access token
   - Login → Save access token
   - Call protected endpoints
   - Refresh token when needed
   - Logout

---

## Common Issues & Solutions

### Issue 1: CORS Errors

**Problem**: Browser blocks requests

**Solution**: Ensure your frontend URL is in the CORS policy:

```csharp
// In Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Add your URL
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

### Issue 2: Cookie Not Being Sent

**Problem**: Refresh token cookie not included

**Solution**: Add `credentials: 'include'` to fetch requests:

```javascript
fetch(url, {
  method: 'POST',
  credentials: 'include', // This is crucial!
  headers: { 'Content-Type': 'application/json' }
});
```

### Issue 3: Token Expired

**Problem**: 401 error with expired token

**Solution**: Implement automatic token refresh (see HTTP Interceptor example)

---

## Support

For issues, questions, or contributions:
- **Email**: mammado89@gmail.com
- **GitHub Issues**: [Create an issue]([https://github.com/yourrepo/issues](https://github.com/BolesGamel123/Doctor-Booking2.API/issues))
- **Documentation**: [Full API docs](https://api.yourdomain.com/swagger)

---

## Changelog

### Version 1.0.0 (2024-01-15)
- Initial release
- JWT authentication
- Google OAuth integration
- User registration and login
- Refresh token rotation
- Rate limiting
- Role-based authorization

---

## License

[Your License Here]

---

**Last Updated**: January 15, 2024
