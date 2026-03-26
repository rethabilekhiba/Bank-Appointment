using Microsoft.AspNetCore.Mvc;

namespace GatewayApi.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IHttpClientFactory _http;
    public AdminController(IHttpClientFactory http) => _http = http;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] object payload)
    {
        var client = _http.CreateClient("data");
        var resp = await client.PostAsJsonAsync("admin/login", payload);
        var content = await resp.Content.ReadFromJsonAsync<object>();
        return StatusCode((int)resp.StatusCode, content);
    }
}
