// Building AI Agents Using C#
// Chapter 12: Integrating Agents with APIs, Databases, and Files
// Section 12.6 — Registering Real Tools with the Agent
// Reference: Chapter 12, §12.6
// ----------------------------------------------------------------------

registry.Register(new AgentTool
{
    Definition = ChatTool.CreateFunctionTool(
        "get_order_status",
        "Look up the status of an order by its id.",
        BinaryData.FromString(
            """{ "type":"object","properties":{"orderId":{"type":"string"}},
                 "required":["orderId"] }""")),
    ExecuteAsync = async argsJson =>
    {
        using var doc = JsonDocument.Parse(argsJson);
        string id = doc.RootElement.GetProperty("orderId").GetString()!;
        return await orderTool.GetOrderStatusAsync(id);
    }
});
