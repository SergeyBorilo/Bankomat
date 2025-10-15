using Bankomat.Api.Common;
using Bankomat.Application.Domain.Transactions.Queries.GetTransactions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bankomat.Api.Domain.Transactions;
    
[Route(Routs.Transactions)]
[ApiController]
[Authorize(Roles = "User,Admin")]
public class TransactionsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetByAccount(Guid accountId)
    {
        var result = await mediator.Send(new GetTransactionsByAccountQuery(accountId));
        return Ok(result);
    }
}
