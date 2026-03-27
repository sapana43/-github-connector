using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using GithubConnector.Models;

namespace GithubConnector.Services
{
    public class GitHubService
    {
        private readonly HttpClient _httpClient;
        private readonly string _token;

        public GitHubService(HttpClient httpClient, IOptions<GitHubSettings> settings)
        {
            _httpClient = httpClient;
            _token = settings.Value.Token;

            _httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("GithubConnector", "1.0"));

            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", _token);

            _httpClient.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json");
            _httpClient.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
        }

        public async Task<object> GetRepositories(string? username = null)
        {
            string url = string.IsNullOrEmpty(username)
                ? "https://api.github.com/user/repos?per_page=30&sort=updated"
                : $"https://api.github.com/users/{username}/repos?per_page=30&sort=updated";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"GitHub API Error: {response.StatusCode} - {error}");
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<object>(json) ?? new { message = "No data" };
        }

        public async Task<object> CreateIssue(string owner, string repo, string title, string? body = null)
        {
            var url = $"https://api.github.com/repos/{owner}/{repo}/issues";

            var payload = new
            {
                title = title,
                body = body ?? ""
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to create issue: {response.StatusCode} - {error}");
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<object>(json) ?? new { };
        }
    }
}