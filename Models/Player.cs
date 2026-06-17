namespace GameServer.Models;

public class Player
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;

    public int Level { get; set; }
    public int Gold { get; set; }
    public string ItemsJson { get; set; } = "[]";
}
