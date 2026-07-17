// Building AI Agents Using C#
// Chapter 13: Security, Identity, and Safe Agent Design
// Section 13.4 — Identity: Acting as the Right User
// Reference: Chapter 13, §13.4
// ----------------------------------------------------------------------

public class OrderTool
{
    private readonly IOrderRepository _repo;
    public OrderTool(IOrderRepository repo) => _repo = repo;

    // The userId comes from the authenticated session, NOT from the model.
    public async Task<string> GetOrderAsync(string userId, string orderId)
    {
        var order = await _repo.GetOrderAsync(orderId);
        if (order is null) return "Order not found.";

        // Authorization check: does THIS user own THIS order?
        if (order.CustomerId != userId)
            return "Order not found.";   // do not reveal it exists

        return $"Order {orderId}: {order.Status}.";
    }
}
