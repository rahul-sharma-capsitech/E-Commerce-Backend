namespace test_app.DTOs.Auth
{
    public class RegisterDto
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool TwoFactorEnabled { get; set; }
    }
}
