namespace MonAPI.Data
{
    public class RefreshTokens
    {
        public int Id { get; set; }

        public string TokenHash { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public DateTime Expires { get; set; }

        public bool IsRevoked { get; set; }

        public bool IsExpired => DateTime.UtcNow >= Expires;
    }
}