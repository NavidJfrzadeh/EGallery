using App.Domain.Entities._0.Common;
using App.Domain.Entities.MessageAgg.Dtos;
using App.Domain.Entities.MessageAgg;

namespace App.Services.Contracts.Message;

public interface IMessageService
{
    Task<Result<bool>> CreateMessage(CreateMessageDto createDto);
    Task<Result<MessageEntity>> GetById(int id, CancellationToken cancellationToken);
    Task<Result<List<MessageEntity>>> GetRecent(CancellationToken cancellationToken);
}