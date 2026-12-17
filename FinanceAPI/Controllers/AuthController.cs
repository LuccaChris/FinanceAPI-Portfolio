using FinanceAPI.Application.DTOs;
using FinanceAPI.Application.UseCases.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FinanceAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LoginUseCase _loginUseCase;

    public AuthController(LoginUseCase loginUseCase)
    {
        _loginUseCase = loginUseCase;
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        try
        {
            return Ok(await _loginUseCase.ExecuteAsync(dto));
        }
        catch (InvalidCredentialsException)
        {
            return Unauthorized(new { message = "Credenciais inválidas." });
        }
    }
}
