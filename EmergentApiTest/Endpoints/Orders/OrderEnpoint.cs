using System.Text.Json;

namespace EmergentApiTest.Endpoints.Orders;

using FastEndpoints;

public class CreateOrderEndpoint (ILogger<CreateOrderEndpoint> logger) : Endpoint<OrderRequest, OrderResponse>
{
    public override void Configure()
    {
        Post("/api/orders");
        AllowAnonymous();
        Description(b => b
            .WithName("CreateOrder")
            .WithTags("Orders")
            .Produces<OrderResponse>(200)
            .Produces<ErrorResponse>(400)
            .Produces<ErrorResponse>(500));
    }

    public override async Task HandleAsync(OrderRequest req, CancellationToken ct)
    {
        var orderId = Guid.NewGuid().ToString();
        
        var jsonRequest = JsonSerializer.Serialize(req);
        logger.LogInformation("Received order request: {JsonRequest}", jsonRequest);

        var response = new OrderResponse
        {
            Success = true,
            Message = "Orden creada exitosamente",
            OrderId = orderId
        };
        await Send.OkAsync(response, ct);
    }
}