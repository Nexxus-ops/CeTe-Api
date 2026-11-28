using CeTe.Notifications.Domain.Model.Aggregates;
using CeTe.Sales.Application.Services;
using CeTe.Sales.Domain.Model.Events;
using CeTe.Shared.Infrastructure.Persistence.EFC.Configuration;
using CeTe.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace CeTe.Notifications.Infrastructure.ACL;

public sealed class RecordSaleConfirmation(CeTeDb db) : BaseRepository(db), ISaleConfirmedHandler
{
    public void Handle(SaleConfirmed saleConfirmed) => Add(new Notification
    {
        EventKey = $"sale-confirmed:{saleConfirmed.SaleId:D}",
        Message = "Sale confirmed."
    });
}
