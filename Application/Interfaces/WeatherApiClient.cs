using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Text.Json;

namespace AggregateApi.Application.Interfaces
{
    public class WeatherApiClient : IWeatherApiClient
    {
        private readonly HttpClient _client;

        public WeatherApiClient GetCurrentWeatherAsync(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("Weather_Api_Client");
            return  _client;
        }

    }
}
