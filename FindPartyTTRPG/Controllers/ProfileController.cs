using System.Security.Claims;
using FindPartyTTRPG.Data;
using FindPartyTTRPG.Data.Entities;
using FindPartyTTRPG.DTO.EntitiesDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindPartyTTRPG.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProfileController(AppDbContext db, UserManager<User> userManager) : ControllerBase
{
    private readonly AppDbContext _db = db;
    private readonly UserManager<User> _userManager = userManager;

    private Guid GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(claim, out Guid id))
            throw new InvalidOperationException("Invalid user id");
        return id;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetCurrentUserId();
        
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Tags)
            .Include(u => u.Friends)
            .FirstOrDefaultAsync(u => u.Id == userId);
        
        if (user is null)
            return NotFound();
        
        return Ok(new ProfileDto(user.Id,
            user.UserName ?? "",
            user.Email ?? "",
            user.Description,
            user.Tags.Select(t => t.Name).ToList(),
            user.Friends.Select(f => new UserDto(f.Id, f.UserName ?? "", f.Email ?? "")).ToList()
        ));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto profile)
    {
        var userId = GetCurrentUserId();
        
        var user = await _db.Users
            .Include(u => u.Tags)
            .FirstOrDefaultAsync(u => u.Id == userId);
        
        if (user is null)
            return NotFound();

        user.Description = profile.Description ?? "";

        if (profile.Tags is not null)
        {
            var ids = profile.Tags.Distinct().ToList();
            
            var tags = await _db.Tags
                .Where(t => ids.Contains(t.Id))
                .ToListAsync();
            
            user.Tags.Clear();
            foreach (var tag in tags)
                user.Tags.Add(tag);
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("friends/{friendId:guid}")]
    public async Task<IActionResult> AddFriend(Guid friendId)
    {
        var userId = GetCurrentUserId();
        
        if (userId == friendId)
            return BadRequest("Cannot add yourself as a friend");

        var users = await _db.Users
            .Include(u => u.Friends)
            .Where(u => u.Id == userId || u.Id == friendId)
            .ToListAsync();
        
        var me = users.FirstOrDefault(u => u.Id == userId);
        var friend = users.FirstOrDefault(u => u.Id == friendId);
        
        if (me is null)
            return NotFound("Current user not found");
        if (friend is null)
            return NotFound($"User {friendId} not found");

        if (me.Friends.Any(f => f.Id == friendId))
            return Conflict("Already friends");
        
        me.Friends.Add(friend);
        friend.Friends.Add(me);

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("friends/{friendId:guid}")]
    public async Task<IActionResult> RemoveFriend(Guid friendId)
    {
        var userId = GetCurrentUserId();

        var users = await _db.Users
            .Include(u => u.Friends)
            .Where(u => u.Id == userId || u.Id == friendId)
            .ToListAsync();
        
        var me = users.FirstOrDefault(u => u.Id == userId);
        var friend = users.FirstOrDefault(u => u.Id == friendId);

        if (me is null) return NotFound();
        
        me.Friends.RemoveAll(f => f.Id == friendId);
        friend?.Friends.RemoveAll(f => f.Id == userId);
        
        await _db.SaveChangesAsync();
        return NoContent();
    }
    
}