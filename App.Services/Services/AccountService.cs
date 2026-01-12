using App.Domain.Entities._0.Common;
using App.Services.Contracts.Account;

namespace App.Services.Services;

public class AccountService : IAccountService
{
    public async Task<Result<bool>> Login(string userName, string password, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
