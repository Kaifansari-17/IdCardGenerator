using iText.Html2pdf;
using iText.Kernel.Pdf;

public class PdfService
{
    public byte[] GeneratePdf(string html)
    {
        using var stream = new MemoryStream();
        using var writer = new PdfWriter(stream);
        using var pdf = new PdfDocument(writer);

        var props = new ConverterProperties();
        HtmlConverter.ConvertToPdf(html, pdf, props);

        return stream.ToArray();
    }
}
