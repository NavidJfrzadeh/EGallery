using App.Domain.Entities._0.Common;

namespace App.Services.Contracts.Account;

public interface IAccountService
{
    Task<Result<bool>> Login(string userName, string password, CancellationToken cancellationToken);
}
