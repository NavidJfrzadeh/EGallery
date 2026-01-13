using App.Domain.Entities.MessageAgg;
using App.Domain.Entities.MessageAgg.Dtos;

namespace App.Services.Contracts.Message;

public interface IMessageRepository
{
    Task<bool> CreateMessage(CreateMessageDto createDto);
    Task<MessageEntity> GetById(int id, CancellationToken cancellationToken);
    Task<List<MessageEntity>> GetRecent(CancellationToken cancellationToken);
}
