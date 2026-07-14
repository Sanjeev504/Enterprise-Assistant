namespace EnterpriseAssistant.Api.Tools;
public class ReportTool
{
    public async Task<string> GeneratePdfAsync(
        string reportData)
    {
        var file =
            $"reports/report_{Guid.NewGuid()}.pdf";

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Content()
                    .Text(reportData);
            });
        })
        .GeneratePdf(file);

        return file;
    }
}
