namespace MonAPI.Models
{

    public record LoginRequest(
        string Username,
        string Password,
        string Audience
    );

    public record RefreshRequest(
        string Username,
        string RefreshToken,
        string Audience
    );
}
