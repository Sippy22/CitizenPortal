namespace MsunduziCitizenPortal.Services
{
    public class TokenService
    {
        public string GenerateToken()
        {
            // Simple GUID token
            return Guid.NewGuid().ToString("N"); // "N" format removes hyphens
        }

        public string GenerateTokenWithTimestamp()
        {
            // GUID + timestamp for uniqueness
            return $"{Guid.NewGuid():N}_{DateTime.UtcNow:yyyyMMddHHmmss}";
        }

        // ADD THIS METHOD:
        public string GenerateTokenForUser(string userId)
        {
            return $"{userId}_{Guid.NewGuid():N}";
        }
    }
}
