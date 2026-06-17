namespace GameServer.Models;

public class LoginResult
{
    public string playerId { get; set; } = string.Empty;
    public string name { get; set; } = string.Empty;
    public int level { get; set; }
}
