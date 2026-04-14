using BarberApp.Application.Common.Interfaces.Persistence;
using BarberApp.Domain.Entities;
using MediatR;

namespace BarberApp.Application.Invoices.Commands.CreateInvoice;

public record CreateInvoiceCommand(int BarberId, int? AppointmentId, decimal Amount) : IRequest<int>;

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateInvoiceCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = new Invoice
        {
            BarberId = request.BarberId,
            AppointmentId = request.AppointmentId,
            Amount = request.Amount,
            IsActive = true
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync(cancellationToken);

        return invoice.Id;
    }
}
