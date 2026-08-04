using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;

    public AuthController(JwtService jwtService)
    {
        _jwtService = jwtService;
    }

    // Dummy user login model mapping
    public record LoginModel(string Username, string Password);

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginModel model)
    {
        // Mocking user credential verification
        if (model.Username == "admin" && model.Password == "password123")
        {
            var token = _jwtService.GenerateToken(model.Username, "Admin");
            return Ok(new { Token = token });
        }

        return Unauthorized("Invalid credentials provided.");
    }

    // Secure endpoint requiring a validated JWT token payload
    [HttpGet("protected")]
    [Authorize]
    public IActionResult GetProtectedData()
    {
        return Ok(new { Message = "Access granted! This data is secured by JWT validation." });
    }
}
