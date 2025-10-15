using Bankomat.Api.Common;
using Bankomat.Api.Domain.BankAccounts.Requests;
using Bankomat.Application.Domain.BankAccounts.Commands.CreateBankAccount;
using Bankomat.Application.Domain.BankAccounts.Commands.DeleteBankAccount;
using Bankomat.Application.Domain.BankAccounts.Commands.Deposit;
using Bankomat.Application.Domain.BankAccounts.Commands.UpdateBankAccount;
using Bankomat.Application.Domain.BankAccounts.Commands.Withdraw;
using Bankomat.Application.Domain.BankAccounts.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bankomat.Api.Domain.BankAccounts;

[Route(Routs.BankAccounts)]
[ApiController]
[Authorize(Roles = "User,Admin")]
public class BankAccountsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BankAccountDto>>> Get(CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetAllBankAccountsQuery(), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var account = await mediator.Send(new GetBankAccountByIdQuery(id));
        return Ok(account);
    }

    [HttpGet("{accountId}/balance")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBalance(Guid accountId)
    {
        var result = await mediator.Send(new GetBalanceQuery(accountId));
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Create(CreateBankAccountCommand command)
    {
        var id = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBankAccountCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest("ID mismatch.");
        }
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteBankAccountCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/deposit")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Deposit(Guid id, [FromBody] DepositRequest request,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new DepositCommand(id, request.Amount), cancellationToken);
        return Ok();
    }

    [HttpPost("{id:guid}/withdraw")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Withdraw(Guid id, [FromBody] WithdrawRequest request, CancellationToken ct)
    {
        await mediator.Send(new WithdrawCommand(id, request.Amount), ct);
        return Ok();
    }
}

