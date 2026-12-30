using AccountingSystem.Api.Data;
using AccountingSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccountingSystem.Api.Controllers;

public record AccountRequest(int Number, string Name, AccountType Type);

[ApiController]
[Route("api/[controller]")]
public class AccountsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<Account>> GetAll() =>
        await db.Accounts.OrderBy(a => a.Number).ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Account>> Create(AccountRequest request)
    {
        if (await db.Accounts.AnyAsync(a => a.Number == request.Number))
            return Conflict("Account number already exists");

        var account = new Account
        {
            Number = request.Number,
            Name = request.Name,
            Type = request.Type
        };
        db.Accounts.Add(account);
        await db.SaveChangesAsync();
        return Created($"api/accounts/{account.Id}", account);
    }
}