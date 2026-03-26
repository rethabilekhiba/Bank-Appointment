using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatewayApi.Controllers;

[ApiController]
[Route("api/branches")]
public class BranchesController : ControllerBase
{
    private readonly IHttpClientFactory _http;
    public BranchesController(IHttpClientFactory http) => _http = http;

    private HttpClient AuthClient()
    {
        var client = _http.CreateClient("data");
        var auth = Request.Headers.Authorization.ToString();
        if (!string.IsNullOrEmpty(auth))
            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", auth);
        return client;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var client = _http.CreateClient("data");
        var resp = await client.GetFromJsonAsync<object>("branches");
        return Ok(resp);
    }

    [HttpGet("{id}/available-slots")]
    public async Task<IActionResult> GetAvailable(Guid id, [FromQuery] string date)
    {
        var client = _http.CreateClient("data");
        var url = $"availability/{id}?date={date}";
        var resp = await client.GetAsync(url);
        var content = await resp.Content.ReadFromJsonAsync<object>();
        return StatusCode((int)resp.StatusCode, content);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] object payload)
    {
        var client = AuthClient();
        var resp = await client.PostAsJsonAsync("branches", payload);
        var content = await resp.Content.ReadFromJsonAsync<object>();
        return StatusCode((int)resp.StatusCode, content);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] object payload)
    {
        var client = AuthClient();
        var resp = await client.PutAsJsonAsync($"branches/{id}", payload);
        var content = await resp.Content.ReadFromJsonAsync<object>();
        return StatusCode((int)resp.StatusCode, content);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var client = AuthClient();
        var resp = await client.DeleteAsync($"branches/{id}");
        return StatusCode((int)resp.StatusCode);
    }
}
