// Services/PdfService.cs
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ResumeBuilder.Client.Models;

public class PdfService
{
    public byte[] GeneratePdf(ResumeData resume)
    {
        QuestPDF.Settings.License = LicenseType.Community; // Бесплатная лицензия

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Content().Column(column =>
                {
                    column.Item().Text(resume.FullName).Bold().FontSize(20);
                    column.Item().Text(resume.JobTitle).FontSize(14);

                    // Добавьте другие поля резюме...
                });
            });
        });

        return document.GeneratePdf();
    }
}