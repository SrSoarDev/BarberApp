using BarberApp.Application.Invoices.Commands.CreateInvoice;
using BarberApp.Application.Invoices.Queries.GetInvoices;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

public class InvoicesController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<InvoiceDto>>> GetInvoices([FromQuery] int? barberId)
    {
        return await Mediator.Send(new GetInvoicesQuery(barberId));
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateInvoiceCommand command)
    {
        return await Mediator.Send(command);
    }
}
