# Local Development Proxy

A simple proxy to solve CORS issues when connecting frontend (localhost) to remote backend.

## Quick Setup

1. **Configure remote server** in `appsettings.json`:
   ```json
   {
     "ReverseProxy": {
       "Clusters": {
         "remote-server": {
           "Destinations": {
             "destination1": {
               "Address": "http://YOUR_REMOTE_IP:5000"
             }
           }
         }
       }
     }
   }
   ```

2. **Run the proxy**:
   ```bash
   # Windows
   run-proxy.bat
   
   # Mac/Linux  
   ./run-proxy.sh
   
   # Or Docker
   docker-compose up -d
   ```

3. **Update frontend**: Point API calls to `http://localhost:5000`

## Frontend Setup

**Before**: `http://192.168.1.100:5000/api/endpoint`
**After**: `http://localhost:5000/api/endpoint`

```javascript
// API base URL
const API_BASE_URL = 'http://localhost:5000';

// Include credentials for cookies
const response = await fetch(`${API_BASE_URL}/api/endpoint`, {
  credentials: 'include'
});
```

## Verification

- Health check: http://localhost:5000/health
- Should show: "Local Dev Proxy is running!"

## Troubleshooting

- **Port in use**: Change `LocalPort` in `appsettings.json`
- **Remote server unreachable**: Check IP/port in config
- **Cookies not working**: Ensure `credentials: 'include'` in requests
