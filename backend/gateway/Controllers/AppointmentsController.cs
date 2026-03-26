using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace GatewayApi.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IHttpClientFactory _http;
    public AppointmentsController(IHttpClientFactory http) => _http = http;

    private HttpClient AuthClient()
    {
        var client = _http.CreateClient("data");
        var auth = Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(auth))
            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", auth);
        return client;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] object payload)
    {
        var client = _http.CreateClient("data");
        var resp = await client.PostAsJsonAsync("appointments", payload);
        var content = await resp.Content.ReadFromJsonAsync<object>();
        return StatusCode((int)resp.StatusCode, content);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var client = _http.CreateClient("data");
        var resp = await client.GetFromJsonAsync<object>($"appointments/{id}");
        return Ok(resp);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? excludeStatus, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var client = AuthClient();
        var url = $"appointments?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(excludeStatus))
            url += $"&status={excludeStatus}";
        var resp = await client.GetFromJsonAsync<object>(url);
        return Ok(resp);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var client = AuthClient();
        var resp = await client.PatchAsync($"appointments/{id}/approve", null);
        var content = await resp.Content.ReadFromJsonAsync<object>();
        return StatusCode((int)resp.StatusCode, content);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/resolve")]
    public async Task<IActionResult> Resolve(Guid id)
    {
        var client = AuthClient();
        var resp = await client.PatchAsync($"appointments/{id}/resolve", null);
        var content = await resp.Content.ReadFromJsonAsync<object>();
        return StatusCode((int)resp.StatusCode, content);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var client = AuthClient();
        var resp = await client.DeleteAsync($"appointments/{id}");
        return StatusCode((int)resp.StatusCode);
    }
}
