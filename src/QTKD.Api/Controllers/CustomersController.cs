using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QTKD.Api.Dtos;
using QTKD.Infrastructure.Persistence;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly QtkdDbContext _db;

    public CustomersController(QtkdDbContext db)
    {
        _db = db;
    }

    /// <summary>Lấy danh sách khách hàng kèm số hợp đồng đang có.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CustomerListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CustomerListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var customers = await _db.Customers
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new CustomerListItemDto(
                x.Id,
                x.Name,
                x.Status,
                x.TaxCode,
                x.Email,
                x.Phone,
                x.Contracts.Count))
            .ToListAsync(cancellationToken);

        return Ok(customers);
    }
}
