namespace EnterpriseAssistant.Api.Workflows;
public class ReportWorkflow
{
    public async Task<string> ExecuteAsync(
        string quarter,
        string email)
    {
        var sales =
            await _sqlTool.GetQuarterSalesAsync(
                quarter);

        var report =
            await _reportTool.GeneratePdfAsync(
                sales);

        await _emailTool.SendEmailAsync(
            email,
            "Quarterly Sales Report",
            report);

        return "Workflow completed";
    }
}
