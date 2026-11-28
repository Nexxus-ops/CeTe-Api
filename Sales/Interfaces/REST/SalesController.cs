using CeTe.Sales.Application.Results;
using CeTe.Sales.Domain.Model.Queries;
using CeTe.Sales.Application.Services;
using CeTe.Sales.Interfaces.REST.Resources;
using CeTe.Sales.Interfaces.REST.Transform;
using CeTe.Shared.Interfaces.REST;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CeTe.Sales.Interfaces.REST;

[ApiController]
[Route("api/v1/sales")]
[Authorize]
[Tags("Sales")]
public sealed class SalesController(
    ISalesCommandService commands,
    ISalesQueryService queries) : ControllerBase
{
    [HttpGet]
    public Task<SaleResult[]> GetAll() => queries.Sales(new GetSalesQuery());

    [HttpPost]
    [Authorize(Roles = "Admin,Sales")]
    [EndpointSummary("Confirm a sale and issue a demonstration receipt")]
    [EndpointDescription("Records the sale, its payment method, the stock movement and its receipt atomically. Send a new UUID for each sale. Retrying the same UUID with the same payload returns the existing sale.")]
    [ProducesResponseType<SaleResult>(StatusCodes.Status200OK, "application/json", Description = "The sale was confirmed or an identical request was replayed.")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "A valid session is required.")]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Only administrators and sales staff can confirm a sale.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status404NotFound, "application/json", Description = "A product or the warehouse was not found in your company.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status409Conflict, "application/json", Description = "Stock is insufficient, the UUID was used for a different request, or data changed concurrently.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status422UnprocessableEntity, "application/json", Description = "Use a valid UUID, one line per active product, positive quantities and CASH, CARD or TRANSFER.")]
    public Task<SaleResult> Create(ConfirmSaleResource resource) => commands.Checkout(resource.ToCommand());

    [HttpPatch("{id:guid}/cancel")]
    [Authorize(Roles = "Admin")]
    public Task<SaleResult> Cancel(Guid id) => commands.CancelSale(id);

    [HttpGet("{id:guid}/receipt")]
    [Authorize(Roles = "Admin,Sales")]
    [EndpointSummary("Retrieve a sale's historical receipt")]
    [EndpointDescription("Use the sale UUID. Returns the sale's stored line items and prices, merchant, payment method and issue time. This demonstration receipt is for academic use.")]
    [ProducesResponseType<ReceiptResult>(StatusCodes.Status200OK, "application/json", Description = "Historical receipt, with amounts in PEN and the sale's current status.")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "A valid session is required.")]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Only administrators and sales staff can view receipts.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status404NotFound, "application/json", Description = "The sale or receipt was not found in your company.")]
    public Task<ReceiptResult> Receipt(Guid id) => queries.Receipt(new GetReceiptBySaleIdQuery(id));
}
