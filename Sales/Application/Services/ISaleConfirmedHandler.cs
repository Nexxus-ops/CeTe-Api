using CeTe.Sales.Domain.Model.Events;

namespace CeTe.Sales.Application.Services;

public interface ISaleConfirmedHandler
{
    // Stages the event's effects in the participating unit of work.
    void Handle(SaleConfirmed saleConfirmed);
}
