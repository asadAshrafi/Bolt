namespace Bolt.Identity.Application.DTOs
{
    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // Captured from the request at the controller level, passed in here
        public string? DeviceInfo { get; set; }
        public string? IpAddress { get; set; }
    }
}
