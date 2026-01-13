using App.Domain.Entities.MessageAgg;
using App.Domain.Entities.MessageAgg.Dtos;
using App.Infra.DataBase;
using App.Services.Contracts.Message;
using Microsoft.EntityFrameworkCore;

namespace App.Infra.EfCore.Repositories;

internal class MessageRepository(AppDbContext _context) : IMessageRepository
{
    public async Task<bool> CreateMessage(CreateMessageDto createDto)
    {
        var newMessage = new MessageEntity()
        {
            Name = createDto.Name,
            Email = createDto.Email,
            Comment = createDto.Comments
        };
        await _context.AddAsync(newMessage);
        await _context.SaveChangesAsync();
        return newMessage.Id > 0;
    }

    public async Task<MessageEntity> GetById(int id, CancellationToken cancellationToken)
    {
        var message = await _context.Messages.AsNoTracking().SingleOrDefaultAsync(m => m.Id == id, cancellationToken);
        return message ?? new MessageEntity() { Name = "", Email = "", Comment = "" };
    }

    public async Task<List<MessageEntity>> GetRecent(CancellationToken cancellationToken)
    {
        var messages = await _context.Messages.AsNoTracking().OrderByDescending(m => m.Id).Take(10).ToListAsync(cancellationToken);
        return messages;
    }
}
