using FindPartyTTRPG.Data;
using FindPartyTTRPG.Data.Entities;
using FindPartyTTRPG.DTO.EntitiesDTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindPartyTTRPG.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController(AppDbContext db) : ControllerBase
{
    private readonly AppDbContext _db = db;
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Id == id);
        if (tag == null)
            return NotFound("Tag not found");
        return Ok(tag);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var tags = await _db.Tags.ToListAsync();
        return Ok(tags);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TagDTO model)
    {
        if (model.Name.Length == 0)
            return BadRequest("Name is required");
        var tag = new Tag()
        {
            Name = model.Name,
            Users = model.Users
        };
        await _db.Tags.AddAsync(tag);
        await  _db.SaveChangesAsync();
        return Ok("Tag added");
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid Id, [FromBody] TagDTO model)
    {
        if (model.Name.Length == 0)
            return BadRequest("Name is required");
        
        var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Id == Id);
        if (tag == null)
            return NotFound("Tag not found");
        tag.Name = model.Name;
        tag.Users = model.Users;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Id == id);
        if (tag == null)
            return NotFound("Tag not found");
        
        _db.Tags.Remove(tag);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}