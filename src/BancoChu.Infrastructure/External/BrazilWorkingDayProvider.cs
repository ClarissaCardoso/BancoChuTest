using BancoChu.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace BancoChu.Infrastructure.External
{
    public class BrazilWorkingDayProvider : IWorkingDayProvider
    {
        private readonly HttpClient _http;
        private readonly ILogger<BrazilWorkingDayProvider> _logger;
        private readonly IMemoryCache _cache;
        private readonly string _baseUrl;
        private readonly TimeSpan _cacheDuration;

        public BrazilWorkingDayProvider(
            HttpClient http, 
            ILogger<BrazilWorkingDayProvider> logger, 
            IMemoryCache cache, 
            IConfiguration configuration)
        {
            _http = http;
            _logger = logger;
            _cache = cache;
            _baseUrl = configuration["WorkingDayApi:Url"] ?? throw new ArgumentNullException("WorkingDayApi:Url not configured");
            if (!int.TryParse(configuration["WorkingDayApi:CacheDurationHours"], out int hours)) { hours = 24; }
            _cacheDuration = TimeSpan.FromHours(hours);
        }

        public async Task<bool> IsWorkingDayAsync(DateTime date)
        {
            string cacheKey = $"holidays-{date.Year}";

            if (!_cache.TryGetValue(cacheKey, out List<HolidayResponse> holidays))
            {
                string url = $"{_baseUrl}{date.Year}";

                try
                {
                    holidays = await _http.GetFromJsonAsync<List<HolidayResponse>>(url) ?? new List<HolidayResponse>();
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, $"Falha na requisição à API externa. Url: {url}");
                    return false;
                }

                _cache.Set(cacheKey, holidays, TimeSpan.FromHours(24));
            }

            bool isHoliday = holidays.Any(h => h.Date.Date == date.Date);

            bool isWeekend = date.DayOfWeek == DayOfWeek.Saturday ||
                             date.DayOfWeek == DayOfWeek.Sunday;

            return !isHoliday && !isWeekend;
        }

        public class HolidayResponse
        {
            public DateTime Date { get; set; }
            public string? Name { get; set; }
            public string? Type { get; set; }
        }
    }
}