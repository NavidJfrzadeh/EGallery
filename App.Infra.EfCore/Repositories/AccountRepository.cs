using App.Services.Contracts.Account;

namespace App.Infra.EfCore.Repositories;

public class AccountRepository : IAccountRepository
{
    public async Task<bool> Login(string userName, string password, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
