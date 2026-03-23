using System.Collections.Concurrent;

namespace JobMarketPlace.API.Authentication
{
    public class InMemoryUserStore
    {
        private readonly ConcurrentDictionary<string, ApiUser> _usersByApiKey = new();

        public void RegisterUser(ApiUser user)
        {
            _usersByApiKey[user.ApiKey] = user;
        }

        public ApiUser? GetByApiKey(string apiKey)
        {
            _usersByApiKey.TryGetValue(apiKey, out var user);
            return user;
        }
    }
}
