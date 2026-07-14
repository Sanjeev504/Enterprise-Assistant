namespace EnterpriseAssistant.Api.Tools;
public class SqlTool {

    private readonly string _connectionString;

    public SqlTool(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("SalesDb");
    }

    public async Task<string> GetQuarterSalesAsync(
        string quarter)
    {
        using var conn =
            new SqlConnection(_connectionString);

        await conn.OpenAsync();

        var sql =
        """
        SELECT
            ProductName,
            SUM(TotalAmount) AS Revenue
        FROM Sales
        WHERE Quarter = @quarter
        GROUP BY ProductName
        """;

        var result =
            await conn.QueryAsync(sql, new { quarter });

        return JsonSerializer.Serialize(result);
    }
}



