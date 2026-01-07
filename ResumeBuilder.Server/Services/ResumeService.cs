using Microsoft.AspNetCore.Components.Forms;
using ResumeBuilder.Client.Models;
using System.Linq.Expressions;
public class ResumeService
{
    private readonly PdfService _pdfService;

    public ResumeService(PdfService pdfService)
    {
        _pdfService = pdfService;
    }
    public byte[] GeneratePdf(ResumeData resume)
    {
        return _pdfService.GeneratePdf(resume);
    }

    // Другие методы: SaveResume, LoadResume и т.д.
}



