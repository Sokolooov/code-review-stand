using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace CodeReviewStand
{
    public class TrelloService
    {
        private const string ApiKey = "6a9a98da344648aabe7b30ac9e0f5a69";
        private const string Token = "ATTA0c4f62beefd3fd018fb95b337f1ad444263f7c54762f4f54e416f07faa1b87a09331C7DD";
        private readonly HttpClient _client = new HttpClient();

        // Получить все доски
        public async Task<JArray> GetBoardsAsync()
        {
            var url = $"https://api.trello.com/1/members/me/boards?key={ApiKey}&token={Token}";
            var response = await _client.GetStringAsync(url);
            return JArray.Parse(response);
        }

        // Получить все карточки доски
        public async Task<JArray> GetCardsAsync(string boardId)
        {
            var url = $"https://api.trello.com/1/boards/{boardId}/cards?key={ApiKey}&token={Token}";
            var response = await _client.GetStringAsync(url);
            return JArray.Parse(response);
        }

        // Переместить карточку в другой список
        public async Task MoveCardAsync(string cardId, string listId)
        {
            var url = $"https://api.trello.com/1/cards/{cardId}?key={ApiKey}&token={Token}&idList={listId}";
            var request = new HttpRequestMessage(HttpMethod.Put, url);
            await _client.SendAsync(request);
        }
    }
}