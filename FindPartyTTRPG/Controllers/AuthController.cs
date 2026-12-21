using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FindPartyTTRPG.Data;
using FindPartyTTRPG.Data.Entities;
using FindPartyTTRPG.DTO.AuthDTO;
using FindPartyTTRPG.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FindPartyTTRPG.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<User> userManager, IConfiguration config, AuthService authService, AppDbContext dbContext) : ControllerBase
{
    private readonly UserManager<User> _userManager = userManager;
    private readonly IConfiguration _config = config;
    private readonly AuthService _authService = authService;
    private readonly AppDbContext _db = dbContext;
    
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDTO model)
    {
        var user = new User { UserName = model.UserName, Email = model.Email };
        var result = await _userManager.CreateAsync(user, model.Password);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);
        
        return Ok("User registered successfully");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            return Unauthorized("Invalid email or password");
        
        var (rawRefresh, refreshTokenHash) = AuthService.GenerateRefreshToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
        });
        await _db.SaveChangesAsync();
        
        
        var accessTokenString = await _authService.GenerateAccessToken(user);
        
        return Ok(new
        {
            accessToken = accessTokenString,
            refreshToken = rawRefresh,
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshDTO request)
    {
        var hash = AuthService.Hash(request.RawToken);
        var stored = await _db.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (stored is null || stored.IsRevoked || stored.ExpiresAt <= DateTime.UtcNow)
            return Unauthorized("Invalid or expired refresh token!!!!");

        var (newRaw, newHash) = AuthService.GenerateRefreshToken();
        stored.RevokedAt = DateTime.UtcNow;
        stored.ReplacedByTokenHash = newHash;
        
        _db.RefreshTokens.Add(new RefreshToken()
        {
            UserId = stored.UserId,
            TokenHash = newHash,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
        });

        await _db.SaveChangesAsync();
        
        var accessToken = await _authService.GenerateAccessToken(stored.User);
        return Ok(new
        {
            accessToken,
            refreshToken = newRaw,
        });
    }
    
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var tokens = await _db.RefreshTokens
            .Where(t => t.UserId.ToString() == userId && t.RevokedAt == null)
            .ToListAsync();

        tokens.ForEach(t => t.RevokedAt = DateTime.UtcNow);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}