using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using MsunduziCitizenPortal.Interfaces;
using System.Text;

namespace MsunduziCitizenPortal.Services
{
    public class PdfTextExtractor : IPdfTextExtractor
    {
        public async Task<string> ExtractTextFromPdf(IFormFile pdfFile)
        {
            using var memoryStream = new MemoryStream();
            await pdfFile.CopyToAsync(memoryStream);

            return ExtractTextFromPdfBytes(memoryStream.ToArray());
        }

        private string ExtractTextFromPdfBytes(byte[] pdfBytes)
        {
            var text = new StringBuilder();

            using (var reader = new PdfReader(pdfBytes))
            {
                for (int page = 1; page <= reader.NumberOfPages; page++)
                {
                    var strategy = new SimpleTextExtractionStrategy();
                    // CORRECTION: Call the static method from the iTextSharp class
                    var currentText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(reader, page, strategy);
                    text.AppendLine(currentText);
                }
            }

            return text.ToString();
        }
    }
}