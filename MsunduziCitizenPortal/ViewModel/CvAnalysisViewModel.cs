namespace MsunduziCitizenPortal.ViewModel
{
    public class CvAnalysisViewModel
    {
        public IFormFile CvFile { get; set; }
        public string? JobTitle { get; set; }
        public string? AnalysisResult { get; set; }
        public bool HasResult => !string.IsNullOrEmpty(AnalysisResult);
    }
}
