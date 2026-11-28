using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QTKD.Api.Dtos;
using QTKD.Infrastructure.Persistence;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/contracts")]
public class ContractsController : ControllerBase
{
    private readonly QtkdDbContext _db;

    public ContractsController(QtkdDbContext db)
    {
        _db = db;
    }

    /// <summary>Lấy chi tiết một hợp đồng theo id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ContractDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContractDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var contract = await _db.Contracts
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ContractDetailDto(
                x.Id,
                x.ContractNo,
                x.CustomerId,
                x.Customer.Name,
                x.Customer.TaxCode,
                x.StartDate,
                x.EndDate,
                x.Status,
                x.Notes,
                x.CreatedAt,
                x.UpdatedAt))
            .SingleOrDefaultAsync(cancellationToken);

        if (contract is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Không tìm thấy hợp đồng",
                detail: $"Không có hợp đồng với id '{id}'.");
        }

        return Ok(contract);
    }
}
