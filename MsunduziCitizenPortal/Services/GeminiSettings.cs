namespace MsunduziCitizenPortal.Services
{
    /// <summary>
    /// Gemini API settings shared by the AI controllers.
    /// The key is loaded from configuration in Program.cs ("Gemini:ApiKey"),
    /// so it never has to be written in source code.
    /// </summary>
    public static class GeminiSettings
    {
        public static string ApiKey { get; set; } = string.Empty;

        public static string Model { get; set; } = "gemini-3-flash-preview";

        public static string Endpoint =>
            $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent?key={ApiKey}";
    }
}
