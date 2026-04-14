using BarberApp.Application.Common.Interfaces.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BarberApp.Application.Invoices.Queries.GetInvoices;

public record InvoiceDto(int Id, int BarberId, int? AppointmentId, decimal Amount, DateTime CreatedAt);

public record GetInvoicesQuery(int? BarberId) : IRequest<List<InvoiceDto>>;

public class GetInvoicesQueryHandler : IRequestHandler<GetInvoicesQuery, List<InvoiceDto>>
{
    private readonly IApplicationDbContext _context;

    public GetInvoicesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<InvoiceDto>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Invoices
            .AsNoTracking()
            .Where(i => i.IsActive);

        if (request.BarberId.HasValue)
        {
            query = query.Where(i => i.BarberId == request.BarberId.Value);
        }

        return await query
            .Select(i => new InvoiceDto(i.Id, i.BarberId, i.AppointmentId, i.Amount, i.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
