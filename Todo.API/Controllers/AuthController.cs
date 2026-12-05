using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Todo.API.DTOs;
using Todo.API.Models;
using Todo.API.Repositories.Interfaces;

namespace Todo.API.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController(
    IUserRepository users,
    IPasswordHasher<User> passwordHasher,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
            return Conflict("A user with this email already exists.");

        var user = new User { Name = request.Name.Trim(), Email = email };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        await users.AddAsync(user, cancellationToken);
        await users.SaveChangesAsync(cancellationToken);

        return StatusCode(StatusCodes.Status201Created, CreateResponse(user));
    }

    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(request.Email.Trim(), cancellationToken);
        if (user?.PasswordHash is null ||
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return Unauthorized("Invalid email or password.");

        return Ok(CreateResponse(user));
    }

    private AuthResponse CreateResponse(User user)
    {
        var jwt = configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["SigningKey"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(30);
        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims:
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email)
            ],
            expires: expires,
            signingCredentials: credentials);

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token),
            new UserResponse(user.Id, user.Name, user.Email, new DateTimeOffset(user.CreatedAt, TimeSpan.Zero)));
    }
}
