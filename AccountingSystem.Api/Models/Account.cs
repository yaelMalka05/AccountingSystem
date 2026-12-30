namespace AccountingSystem.Api.Models;

public enum AccountType
{
    Customer,
    Supplier,
    Income,
    Expense,
    Asset,
    Liability,
    Equity
}

public class Account
{
    public int Id { get; set; }
    public int Number { get; set; }
    public required string Name { get; set; }
    public AccountType Type { get; set; }
}