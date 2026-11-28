using CeTe.Procurement.Domain.Model.Aggregates;
using CeTe.Procurement.Application.Results;
using CeTe.Procurement.Domain.Model.Queries;
using CeTe.Procurement.Application.Services;
using CeTe.Procurement.Interfaces.REST.Resources;
using CeTe.Procurement.Interfaces.REST.Transform;
using CeTe.Shared.Interfaces.REST;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CeTe.Procurement.Interfaces.REST;

[ApiController]
[Route("api/v1/purchases")]
[Authorize(Roles = "Admin,Warehouse")]
[Tags("Procurement")]
public sealed class ProcurementController(
    IProcurementCommandService commands,
    IProcurementQueryService queries) : ControllerBase
{
    [HttpGet]
    public Task<PurchaseResult[]> GetAll() => queries.Purchases(new GetPurchasesQuery());

    [HttpPost]
    [EndpointSummary("Create a purchase order")]
    [EndpointDescription("Records an order for an existing product in your company. Stock changes when goods are received. Omit warehouseId to use the company's default warehouse.")]
    [ProducesResponseType<PurchaseOrder>(StatusCodes.Status200OK, "application/json", Description = "Order recorded with status ORDERED.")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "A valid session is required.")]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Only administrators and warehouse staff can place orders.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status404NotFound, "application/json", Description = "The product or warehouse was not found in your company.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status409Conflict, "application/json", Description = "Another operation changed the data during this request.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status422UnprocessableEntity, "application/json", Description = "Supply a supplier name, a positive quantity and a non-negative unit cost.")]
    public Task<PurchaseOrder> Create(CreatePurchaseResource resource) => commands.Purchase(resource.ToCommand());

    [HttpPost("{id:guid}/receive")]
    [EndpointSummary("Receive all or part of a purchase order")]
    [EndpointDescription("Records the delivered quantity and increases stock in the order's warehouse in a single transaction. The order becomes PARTIAL while units are pending, or RECEIVED when the full quantity arrives.")]
    [ProducesResponseType<PurchaseOrder>(StatusCodes.Status200OK, "application/json", Description = "Receipt recorded and inventory updated.")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "A valid session is required.")]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Only administrators and warehouse staff can receive orders.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status404NotFound, "application/json", Description = "The order was not found in your company.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status409Conflict, "application/json", Description = "The order was fully received or its data changed concurrently.")]
    [ProducesResponseType<ApiError>(StatusCodes.Status422UnprocessableEntity, "application/json", Description = "The quantity must be positive and cannot exceed the outstanding quantity.")]
    public Task<PurchaseOrder> Receive(Guid id, ReceivePurchaseResource resource) => commands.Receive(id, resource.ToCommand());
}
