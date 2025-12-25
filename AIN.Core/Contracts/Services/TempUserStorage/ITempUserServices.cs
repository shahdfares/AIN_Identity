using AIN.Core.Entities.TempUserStorage;

namespace AIN.Core.Contracts.Services.TempUserStorage
{
    public interface ITempUserServices
    {
        Task SaveTempUserAsync(TempUser user);
        Task<TempUser?> GetTempUserAsync(string email);
        Task DeleteTempUserAsync(string email);
       // Task UpdateTempUserAsync(string email, Action<TempUser> updateAction);
    }
}
