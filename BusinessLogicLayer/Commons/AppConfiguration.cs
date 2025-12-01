namespace BusinessLogicLayer.Commons
{
    public class AppConfiguration
    {
        public DatabaseConfig DatabaseConfig { get; set; } = null!;
        public EmailConfig EmailConfig { get; set; } = null!;
        public ImgBBConfig ImgBBConfig { get; set; } = null!;
        public GoogleConfig GoogleConfig { get; set; } = null!;
        public VietQrConfig VietQrConfig { get; set; } = null!;
        public GuestAppConfig GuestAppConfig { get; set; } = null!;
        public StaffAppConfig StaffAppConfig { get; set; } = null!;
    }

    #region DatabaseConfig
    public class DatabaseConfig
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string CacheInstanceName { get; set; } = string.Empty;
        public bool IsMemoryDB { get; set; } = false;
    }
    #endregion

    #region EmailConfig
    public class EmailConfig
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string SmtpHost { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
    }
    #endregion

    #region ImgBBConfig
    public class ImgBBConfig
    {
        public string ApiKey { get; set; } = string.Empty;
    }
    #endregion

    #region GoogleConfig
    public class GoogleConfig
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
    }
    #endregion

    #region VietQrConfig
    public class VietQrConfig
    {
        public string BankId { get; set; } = string.Empty;
        public string AccountNo { get; set; } = string.Empty;
        public string Template { get; set; } = string.Empty;
    }
    #endregion

    #region GuestAppConfig
    public class GuestAppConfig
    {
        public string BaseUrl { get; set; } = "https://localhost:8081";
    }
    #endregion

    #region StaffAppConfig
    public class StaffAppConfig
    {
        public string BaseUrl { get; set; } = "https://localhost:8080";
    }
    #endregion
}
