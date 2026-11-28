using System.Text.Json.Nodes;
using CeTe.Procurement.Interfaces.REST.Resources;
using CeTe.Sales.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CeTe.Infrastructure.OpenApi;

internal sealed class CoreOperationDocumentation : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // JWT challenges and forbids have an empty body. MVC otherwise infers ProblemDetails.
        if (operation.Responses is { } responses)
        {
            foreach (var status in new[] { "401", "403" })
                if (responses.TryGetValue(status, out var response) && response is OpenApiResponse authResponse)
                    authResponse.Content = null;
        }

        if (operation.RequestBody?.Content is not { } content ||
            !content.TryGetValue("application/json", out var payload))
            return;

        var body = context.ApiDescription.ParameterDescriptions
            .FirstOrDefault(parameter => parameter.Source == BindingSource.Body)?.Type;

        if (body == typeof(CreatePurchaseResource))
            payload.Example = JsonNode.Parse("""
                {
                  "supplierName": "Demo supplier",
                  "productId": "43bc1b1f-49bc-42ac-8637-7d6254332c6e",
                  "quantity": 10,
                  "unitCost": 12.5
                }
                """);
        else if (body == typeof(ReceivePurchaseResource))
            payload.Example = JsonNode.Parse("""{ "quantity": 4 }""");
        else if (body == typeof(ConfirmSaleResource))
            payload.Example = JsonNode.Parse("""
                {
                  "id": "cf3153bd-7b31-4a21-8ea0-10cae4519635",
                  "customerName": "Demo customer",
                  "items": [
                    { "inventoryItemId": "43bc1b1f-49bc-42ac-8637-7d6254332c6e", "quantity": 2 }
                  ],
                  "paymentMethod": "CASH"
                }
                """);
    }
}
