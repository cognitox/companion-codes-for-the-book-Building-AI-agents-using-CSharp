// Building AI Agents Using C#
// Chapter 12: Integrating Agents with APIs, Databases, and Files
// Section 12.4 — Querying a Database as a Tool
// Reference: Chapter 12, §12.4
// ----------------------------------------------------------------------

public class OrderDatabaseTool
{
    private readonly string _connectionString;

    public OrderDatabaseTool(IConfiguration config)
        => _connectionString = config["Db:ConnectionString"]!;

    public async Task<string> GetOrderStatusAsync(string orderId)
    {
        // Parameterized query: the value can never become SQL.
        const string sql =
            "SELECT Status, ShippedDate FROM Orders WHERE OrderId = @id";

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", orderId);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return $"No order found with id '{orderId}'.";

        string status = reader.GetString(0);
        string shipped = reader.IsDBNull(1) ? "not yet shipped"
                                            : reader.GetDateTime(1).ToShortDateString();
        return $"Order {orderId}: status {status}, {shipped}.";
    }
}
