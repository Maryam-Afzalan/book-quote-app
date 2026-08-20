using BookQuoteApi.Data;
using BookQuoteApi.DTOs;
using BookQuoteApi.Models;
using BookQuoteApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookQuoteApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ApplicationDbContext _db;

    private static readonly (string Text, string Author)[] StarterQuotes =
    {
        ("The only way to do great work is to love what you do.", "Steve Jobs"),
        ("Life is what happens when you're busy making other plans.", "John Lennon"),
        ("In the middle of difficulty lies opportunity.", "Albert Einstein"),
        ("It always seems impossible until it's done.", "Nelson Mandela"),
        ("Be yourself; everyone else is already taken.", "Oscar Wilde"),
    };

    public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService, ApplicationDbContext db)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _db = db;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var existing = await _userManager.FindByNameAsync(dto.Username);
        if (existing != null)
        {
            return Conflict(new { message = "Username is already taken." });
        }

        var user = new ApplicationUser
        {
            UserName = dto.Username,
            Email = dto.Email,
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        // Give every new user a starter list of 5 favorite quotes they can edit/remove.
        _db.Quotes.AddRange(StarterQuotes.Select(q => new Models.Quote
        {
            Text = q.Text,
            Author = q.Author,
            UserId = user.Id,
        }));
        await _db.SaveChangesAsync();

        var (token, expiresAt) = _tokenService.CreateToken(user);
        return Ok(new AuthResponseDto { Token = token, Username = user.UserName!, ExpiresAt = expiresAt });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.Username);
        if (user == null)
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var (token, expiresAt) = _tokenService.CreateToken(user);
        return Ok(new AuthResponseDto { Token = token, Username = user.UserName!, ExpiresAt = expiresAt });
    }
}
