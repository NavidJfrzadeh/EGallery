using App.Domain.Entities._0.Common;
using App.Domain.Entities.MessageAgg;
using App.Domain.Entities.MessageAgg.Dtos;
using App.Services.Contracts.Message;

namespace App.Services.Services;

internal class MessageService(IMessageRepository _messageRepo) : IMessageService
{
    public async Task<Result<bool>> CreateMessage(CreateMessageDto createDto)
    {
        var isCreated = await _messageRepo.CreateMessage(createDto);
        if (!isCreated)
            return Result<bool>.Failure("مشکلی پیش آمد در زمان دیگر تلاش کنید", false);
        return Result<bool>.Success("پیام شما با موفقیت ثبت شد", true);
    }

    public async Task<Result<MessageEntity>> GetById(int id, CancellationToken cancellationToken)
    {
        var message = await _messageRepo.GetById(id, cancellationToken);
        if (message.Id == 0)
            return Result<MessageEntity>.Failure($"پیام با شناسه پیدا نشد{id}", default);
        return Result<MessageEntity>.Success(string.Empty, message);
    }

    public async Task<Result<List<MessageEntity>>> GetRecent(CancellationToken cancellationToken)
    {
        var messages = await _messageRepo.GetRecent(cancellationToken);
        if (!messages.Any())
            return Result<List<MessageEntity>>.Failure("موردی یافت نشد", new());
        return Result<List<MessageEntity>>.Success(string.Empty, messages);
    }
}