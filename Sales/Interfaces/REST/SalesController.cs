using CeTe.Sales.Application.Results;
using CeTe.Sales.Domain.Model.Queries;
using CeTe.Sales.Application.Services;
using CeTe.Sales.Interfaces.REST.Resources;
using CeTe.Sales.Interfaces.REST.Transform;
using CeTe.Shared.Interfaces.REST;
using CeTe.Shared.Domain.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Globalization;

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
    [EndpointSummary("List your company's sales history")]
    [EndpointDescription("Use optional from and to in YYYY-MM-DD. Each date includes the full day in Lima (UTC-05:00). Omit both to list all sales. Example: ?from=2026-11-28&to=2026-11-28.")]
    [ProducesResponseType<SaleResult[]>(StatusCodes.Status200OK, "application/json", Description = "Matching sales, newest first. An empty array means no matches.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status401Unauthorized, Description = "A valid session is required.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status422UnprocessableEntity, "application/json", Description = "The date format is invalid or from is later than to.")]
    public Task<SaleResult[]> GetAll(
        [FromQuery, Description("First day to include in Lima, for example 2026-11-28.")] string? from,
        [FromQuery, Description("Last day to include in Lima, for example 2026-11-28.")] string? to) =>
        queries.Sales(GetSalesQuery.ForLimaDates(ParseDate(from), ParseDate(to)));

    private static DateOnly? ParseDate(string? value)
    {
        if (value is null) return null;
        if (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;
        throw new BusinessException("Use YYYY-MM-DD for sale dates.", 422);
    }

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
