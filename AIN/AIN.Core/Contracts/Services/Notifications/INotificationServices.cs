using AIN.Core.Entities.Communities;

namespace AIN.Core.Contracts.Services.Notifications
{
    public interface INotificationServices
   {
       Task CreateMessageNotificationAsync(string senderId, Guid? communityId);
   }
}
