using System.Net.Http.Headers;
using System.Text.Json;

namespace CinemaBooking.Services;

public class TmdbService
{
    private readonly HttpClient _httpClient;

    public TmdbService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        var token = configuration["TMDB:ReadAccessToken"];

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException(
                "TMDB Read Access Token не найден.");
        }

        _httpClient.BaseAddress =
            new Uri("https://api.themoviedb.org/3/");

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<JsonDocument> GetPopularMoviesAsync(int page = 1)
    {
        using var response = await _httpClient.GetAsync(
            $"movie/popular?language=ru-RU&page={Math.Clamp(page, 1, 500)}");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonDocument.Parse(json);
    }

    public async Task<JsonDocument> GetMovieByIdAsync(int movieId)
    {
        using var response = await _httpClient.GetAsync(
            $"movie/{movieId}?language=ru-RU");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonDocument.Parse(json);
    }
}