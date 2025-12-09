namespace AuthService.Services
{
    public class JwtOptions
    {
        public string SecretKey { get; set; } = string.Empty;
        public int ExpireMinutes { get; set; }
    }
}
