namespace App.Services.Contracts.Account;

public interface IAccountRepository
{
    Task<bool> Login(string userName, string password, CancellationToken cancellationToken);
}
