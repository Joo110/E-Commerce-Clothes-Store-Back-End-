using ECommerce_BLL.DTOS;
using ECommerce_BLL.Security;
using ECommerce_BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Register a new user.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register(User userDto)
    {
        if (userDto == null) return BadRequest(new { status = 400, message = "Invalid data." });

        await _userService.RegisterAsync(userDto);
        return Ok(new { status = 200, message = "User registered successfully." });
    }

    /// <summary>
    /// User login.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login(string email, string passwordHash, [FromServices] JwtTokenGenerator jwt)
    {
        var user = await _userService.LoginAsync(email, passwordHash);
        if (user == null)
            return Unauthorized(new { status = 401, message = "Invalid credentials." });

        // هنا ممكن تضيف role من قاعدة البيانات
        string role = "User";

        var token = jwt.GenerateToken(user.Id, user.Email, role);

        return Ok(new { status = 200, token, user });
    }


    /// <summary>
    /// Get user by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user == null)
            return NotFound(new { status = 404, message = $"User with ID {id} not found." });

        return Ok(new { status = 200, data = user });
    }
}
