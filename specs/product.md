# Product Specification

## Purpose
AggregateApi aggregates weather forecast data from multiple sources and caches results for performance.

## Key Features

### 1. Weather Forecast Aggregation
- Fetch weather data from external APIs
- Aggregate multiple forecast sources
- Return unified response

### 2. Caching
- Cache aggregated results to reduce API calls
- Configurable cache expiration
- Improve response times

### 3. Error Handling
- Graceful degradation if external API fails
- Return cached data if available
- Meaningful error messages to clients

## API Endpoints

### GET /api/aggregate/weather
**Request Parameters**:
- `location`: string (required)
- `days`: int (optional, default: 5)

**Response**:
```json
{
  "location": "New York",
  "forecasts": [
    {
      "date": "2026-03-08",
      "temperature": 72,
      "condition": "Sunny"
    }
  ],
  "cachedAt": "2026-03-08T10:00:00Z",
  "expiresAt": "2026-03-08T11:00:00Z"
}