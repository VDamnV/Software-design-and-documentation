namespace Messenger.Api.Models
{

    public enum MessageStatus
    {
        Created,            // Щойно створено клієнтом
        PersistedInQueue,   // Збережено на сервері (у брокері/БД), очікує доставки
        Delivering,         // В процесі доставки через WebSocket/Push
        Delivered,          // Доставлено на пристрій клієнта
        Read                // Прочитано користувачем
    }

    public class Message
    {
        // Унікальний ідентифікатор повідомлення (GUID)
        public Guid Id { get; set; } = Guid.NewGuid();

        // Ідентифікатор чату (діалогу), до якого належить повідомлення
        public Guid ConversationId { get; set; }

        // Ідентифікатор відправника
        public Guid SenderId { get; set; }

        // Текст повідомлення
        public string Text { get; set; } = string.Empty;

        // Час створення повідомлення (за замовчуванням - поточний час UTC)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Поточний статус повідомлення. 
        // Згідно з Lab 1/ADR-003, початковий серверний статус - PersistedInQueue
        public MessageStatus Status { get; set; } = MessageStatus.PersistedInQueue;
    }
}