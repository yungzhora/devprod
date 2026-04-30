using devprod.Config;

namespace devprod.Core
{
    public static class SettingsValidator
    {
        public static void Validate(AppSettings settings)
        {
            if (settings == null)
                throw new Exception("Settings missing");

            if (settings.AllowedOrigins == null || settings.AllowedOrigins.Count == 0)
                throw new Exception("AllowedOrigins пустой");

            if (settings.RateLimit == null)
                throw new Exception("RateLimit отсутствует");

            if (settings.RateLimit.PermitLimit <= 0)
                throw new Exception("PermitLimit должен быть > 0");

            if (settings.RateLimit.WindowSeconds <= 0)
                throw new Exception("WindowSeconds должен быть > 0");
        }
    }
}