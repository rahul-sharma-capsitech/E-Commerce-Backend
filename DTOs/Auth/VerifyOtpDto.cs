namespace test_app.DTOs.Auth
{
    public class VerifyOtpDto
    {
        public string Email { get; set; } = null!;
        public string Otp { get; set; } = null!;
    }

    public class ResendOtpDto
    {
        public string Email { get; set; } = null!;
    }
}
