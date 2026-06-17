using GameServer.Data;
using GameServer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameServer.Controllers;

[ApiController]
[Route("api/player")]
public class PlayerController : ControllerBase
{
    private readonly GameDbContext _db;

    public PlayerController(GameDbContext db) => _db = db;

    [HttpGet("{playerId}")]
    public async Task<IActionResult> GetPlayer(string playerId)
    {
        var player = await _db.Players.FindAsync(playerId);
        if (player == null) return NotFound(new { error = "玩家不存在" });
        return Ok(player);
    }

    [HttpPost("{playerId}/create")]
    public async Task<IActionResult> CreatePlayer(string playerId, [FromBody] CreatePlayerRequest req)
    {
        if (await _db.Players.AnyAsync(p => p.Id == playerId))
            return Conflict(new { error = "玩家已存在" });

        var player = new Player
        {
            Id = playerId,
            Name = req.Name,
            Level = 1,
            Gold = 0,
            ItemsJson = "[]"
        };
        _db.Players.Add(player);
        await _db.SaveChangesAsync();
        return Ok(player);
    }

    [HttpPost("{playerId}/gold/add")]
    public async Task<IActionResult> AddGold(string playerId, [FromBody] AddGoldRequest req)
    {
        if (req.Amount <= 0 || req.Amount > 10000)
            return BadRequest(new { error = "非法数量" });

        var player = await _db.Players.FindAsync(playerId);
        if (player == null) return NotFound(new { error = "玩家不存在" });

        player.Gold += req.Amount;
        await _db.SaveChangesAsync();
        return Ok(new { gold = player.Gold });
    }

    [HttpPost("{playerId}/levelup")]
    public async Task<IActionResult> LevelUp(string playerId)
    {
        var player = await _db.Players.FindAsync(playerId);
        if (player == null) return NotFound(new { error = "玩家不存在" });

        player.Level += 1;
        await _db.SaveChangesAsync();
        return Ok(new { level = player.Level });
    }
}

public class CreatePlayerRequest
{
    public string Name { get; set; } = string.Empty;
}

public class AddGoldRequest
{
    public int Amount { get; set; }
}
