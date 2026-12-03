using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Api.Services;

namespace StudentBudgetApp.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
    {
        UserResponse? user = await _authService.RegisterAsync(request);

        if (user == null)
        {
            return Problem(statusCode: 409, title: "This email is already registered");
        }

        return StatusCode(201, user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        LoginResponse? response = await _authService.LoginAsync(request);

        if (response == null)
        {
            return Problem(statusCode: 401, title: "Email or password is incorrect");
        }

        return Ok(response);
    }
}