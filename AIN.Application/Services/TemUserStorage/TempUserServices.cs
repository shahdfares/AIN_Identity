using AIN.Core.Contracts.Services.TempUserStorage;
using AIN.Core.Entities.TempUserStorage;
using StackExchange.Redis;
using System.Text.Json;

namespace AIN.Application.Services.TemUserStorage
{
    public class TempUserServices : ITempUserServices
    {
        private IDatabase _database;
        public TempUserServices(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        public async Task SaveTempUserAsync(TempUser user)
        {
            var json = JsonSerializer.Serialize(user);
           
            await _database.StringSetAsync($"tempUser:{user.Email}", json, TimeSpan.FromHours(1));

        }
        public async Task<TempUser?> GetTempUserAsync(string email)
        {
            var json = await _database.StringGetAsync($"tempUser:{email}");
           
            return json.IsNullOrEmpty ? null : JsonSerializer.Deserialize<TempUser>(json!);
        }

      //  public async Task UpdateTempUserAsync(string email, Action<TempUser> updateAction)
      //  {
      //      var tempUser = await GetTempUserAsync(email);
      //      if (tempUser == null) throw new Exception("Temp user not found");
      //
      //      updateAction(tempUser); 
      //
      //      await SaveTempUserAsync(tempUser); 
      //  }

        public async Task DeleteTempUserAsync(string email)
                 =>  await _database.KeyDeleteAsync($"tempUser:{email}");


    }
}
