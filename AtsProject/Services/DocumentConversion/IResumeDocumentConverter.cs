namespace AtsProject.Services.DocumentConversion
{
    public interface IResumeDocumentConverter
    {
        byte[] ConvertWordToPdf(Stream wordStream);
    }
}
