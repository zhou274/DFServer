using System.Security.Cryptography;
using System.Text;
using GameServer.Data;
using GameServer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameServer.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly GameDbContext _db;

    public AuthController(GameDbContext db) => _db = db;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || req.Username.Length < 3)
            return BadRequest(new { error = "用户名至少3个字符" });
        if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 6)
            return BadRequest(new { error = "密码至少6个字符" });

        if (await _db.Players.AnyAsync(p => p.Username == req.Username))
            return Conflict(new { error = "用户名已存在" });

        var (hash, salt) = HashPassword(req.Password);
        var token = GenerateToken();
        var player = new Player
        {
            Id = Guid.NewGuid().ToString("N"),
            Name = req.Name ?? req.Username,
            Username = req.Username,
            PasswordHash = hash,
            Salt = salt,
            Token = token,
            Level = 1,
            Gold = 0,
            ItemsJson = "[]"
        };
        _db.Players.Add(player);
        await _db.SaveChangesAsync();

        return Ok(new LoginResult
        {
            playerId = player.Id,
            name = player.Name,
            level = player.Level
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var player = await _db.Players.FirstOrDefaultAsync(p => p.Username == req.Username);
        if (player == null)
            return Unauthorized(new { error = "用户名或密码错误" });

        if (!VerifyPassword(req.Password, player.PasswordHash, player.Salt))
            return Unauthorized(new { error = "用户名或密码错误" });

        player.Token = GenerateToken();
        await _db.SaveChangesAsync();

        return Ok(new LoginResult
        {
            playerId = player.Id,
            name = player.Name,
            level = player.Level
        });
    }

    private static (string hash, string salt) HashPassword(string password)
    {
        var saltBytes = RandomNumberGenerator.GetBytes(16);
        var hashBytes = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password), saltBytes, 100000, HashAlgorithmName.SHA256, 32);
        return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
    }

    private static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        var saltBytes = Convert.FromBase64String(storedSalt);
        var hashBytes = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password), saltBytes, 100000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hashBytes) == storedHash;
    }

    private static string GenerateToken() => Guid.NewGuid().ToString("N");
}

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
