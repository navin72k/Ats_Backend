using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;

namespace AtsProject.Services.DocumentConversion
{
    public sealed class SyncfusionResumeDocumentConverter : IResumeDocumentConverter
    {
        public byte[] ConvertWordToPdf(Stream wordStream)
        {
            ArgumentNullException.ThrowIfNull(wordStream);

            if (wordStream.CanSeek)
            {
                wordStream.Position = 0;
            }

            using var wordDocument = new WordDocument(wordStream, FormatType.Automatic);
            using var renderer = new DocIORenderer();
            using var pdfDocument = renderer.ConvertToPDF(wordDocument);
            using var pdfStream = new MemoryStream();

            pdfDocument.Save(pdfStream);
            return pdfStream.ToArray();
        }
    }
}
