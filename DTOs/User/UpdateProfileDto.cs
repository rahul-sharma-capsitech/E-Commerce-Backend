namespace test_app.DTOs.User
{
    public class UpdateProfileDto
    {
        public string UserId { get; set; } = null!;
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? TwoFactorEnabled { get; set; }
        public string? Provider { get; set; }
        public string? GoogleId { get; set; }
    }
}
