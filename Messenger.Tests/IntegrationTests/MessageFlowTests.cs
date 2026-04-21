using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Messenger.Api.Models;
using Xunit;

namespace Messenger.Tests.IntegrationTests
{

    public class MessageFlowTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public MessageFlowTests(WebApplicationFactory<Program> factory)
        {
            // Створюємо тестовий HTTP-клієнт для взаємодії з нашим API
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task SendMessage_ShouldReturn201_AndSetStatusToPersistedInQueue()
        {
            // 1. Arrange: Підготовка тестових даних
            var testMessage = new Message
            {
                ConversationId = Guid.NewGuid(),
                SenderId = Guid.NewGuid(),
                Text = "Тестове повідомлення для перевірки черги"
            };

            // 2. Act: Виконання POST-запиту до нашого API
            var response = await _client.PostAsJsonAsync("/messages", testMessage);

            // 3. Assert: Перевірка результатів
            
            // Перевіряємо, що сервер відповів статусом 201 Created
            response.EnsureSuccessStatusCode();
            Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);

            // Читаємо тіло відповіді
            var returnedMessage = await response.Content.ReadFromJsonAsync<Message>();

            // Перевіряємо, що повернувся об'єкт
            Assert.NotNull(returnedMessage);
            
            // ПЕРЕВІРКА АРХІТЕКТУРИ ADR-003: 
            // Переконуємось, що повідомлення отримало статус збереження в черзі
            Assert.Equal(MessageStatus.PersistedInQueue, returnedMessage.Status);
            
            // Перевіряємо, що текст не змінився
            Assert.Equal("Тестове повідомлення для перевірки черги", returnedMessage.Text);
            
            // Перевіряємо, що система згенерувала Id для нового повідомлення
            Assert.NotEqual(Guid.Empty, returnedMessage.Id);
        }
    }
}