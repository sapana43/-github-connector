using Microsoft.AspNetCore.Mvc;
using GithubConnector.Services;
using GithubConnector.Models;

namespace GithubConnector.Controllers
{
    [ApiController]
    [Route("api/github")]
    public class GitHubController : ControllerBase
    {
        private readonly GitHubService _service;

        public GitHubController(GitHubService service)
        {
            _service = service;
        }

        // GET: List repositories
        [HttpGet("repos")]
        public async Task<IActionResult> GetRepos([FromQuery] string? username)
        {
            try
            {
                var result = await _service.GetRepositories(username);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // POST: Create issue
        [HttpPost("create-issue")]
        public async Task<IActionResult> CreateIssue([FromBody] CreateIssueRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Owner) ||
                string.IsNullOrWhiteSpace(request.Repo) ||
                string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new { error = "Owner, Repo and Title are required" });
            }

            try
            {
                var result = await _service.CreateIssue(
                    request.Owner, 
                    request.Repo, 
                    request.Title, 
                    request.Body);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}