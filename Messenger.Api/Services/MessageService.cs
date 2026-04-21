using Messenger.Api.Models;
using Messenger.Api.Storage;
using Microsoft.EntityFrameworkCore;

namespace Messenger.Api.Services
{
    public class MessageService
    {
        private readonly ApplicationDbContext _context;

        // Використовуємо Dependency Injection для отримання контексту БД
        public MessageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Message> ProcessIncomingMessageAsync(Message incomingMessage)
        {
            incomingMessage.Status = MessageStatus.PersistedInQueue
            incomingMessage.CreatedAt = DateTime.UtcNow;

            // Додаємо повідомлення в контекст Entity Framework
            _context.Messages.Add(incomingMessage);
            
            // Зберігаємо зміни у фізичну БД SQLite
           // await _context.SaveChangesAsync();

            return incomingMessage;
        }


        public async Task<List<Message>> GetConversationHistoryAsync(Guid conversationId)
        {
            // Шукаємо всі повідомлення, що належать до вказаного чату, і сортуємо за датою
            return await _context.Messages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }
    }
}