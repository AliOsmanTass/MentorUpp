namespace Infrastructure.Configuration;

public class JwtSettings
{
    public const string SectionName = "Jwt";
    
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpireMinutes { get; set; } = 60;
    
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Key))
            throw new InvalidOperationException("JWT Key yapılandırılmamış.");
        
        if (Key.Length < 32)
            throw new InvalidOperationException("JWT Key en az 32 karakter olmalıdır.");
        
        if (string.IsNullOrWhiteSpace(Issuer))
            throw new InvalidOperationException("JWT Issuer yapılandırılmamış.");
        
        if (string.IsNullOrWhiteSpace(Audience))
            throw new InvalidOperationException("JWT Audience yapılandırılmamış.");
    }
}
