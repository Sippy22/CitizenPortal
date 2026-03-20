namespace MsunduziCitizenPortal.Interfaces
{
    public interface  IPdfTextExtractor
    {
        Task<string> ExtractTextFromPdf(IFormFile pdfFile);
    }
}
