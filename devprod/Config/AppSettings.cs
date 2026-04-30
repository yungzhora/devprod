namespace devprod.Config
{
    public class AppSettings
    {
        public string Mode { get; set; }
        public List<string> AllowedOrigins { get; set; }
        public RateLimitSettings RateLimit { get; set; }
    }

    public class RateLimitSettings
    {
        public int PermitLimit { get; set; }
        public int WindowSeconds { get; set; }
    }
}