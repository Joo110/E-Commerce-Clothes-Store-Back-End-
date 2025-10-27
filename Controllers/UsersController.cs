using ECommerce_BLL.DTOS;
using ECommerce_BLL.Security;
using ECommerce_BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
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

    public class LoginRequest
    {
        public string EmailOrUsername { get; set; }
        public string Password { get; set; }
    }
    /// <summary>
    /// User login.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, [FromServices] JwtTokenGenerator jwt)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.EmailOrUsername) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { status = 400, message = "Email or password is missing." });

        var user = await _userService.LoginAsync(request.EmailOrUsername, request.Password);
        if (user == null)
            return Unauthorized(new { status = 401, message = "Invalid credentials." });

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

    /// <summary>
    /// Get All Users.
    /// </summary>
    [HttpGet]
    [Route("all")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }
}
