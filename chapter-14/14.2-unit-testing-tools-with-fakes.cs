// Building AI Agents Using C#
// Chapter 14: Testing, Debugging, and Evaluating AI Agents
// Section 14.2 — Unit-Testing Tools with Fakes
// Reference: Chapter 14, §14.2
// ----------------------------------------------------------------------

public class OrderToolTests
{
    private class FakeRepo : IOrderRepository
    {
        public Task<Order?> GetOrderAsync(string id) =>
            Task.FromResult<Order?>(new Order(id, CustomerId: "user-1", Status: "Shipped"));
    }

    [Fact]
    public async Task Denies_access_to_another_users_order()
    {
        var tool = new OrderTool(new FakeRepo());

        // user-2 tries to read an order owned by user-1.
        string result = await tool.GetOrderAsync(userId: "user-2", orderId: "A1");

        Assert.Equal("Order not found.", result);   // must not leak the order
    }
}
