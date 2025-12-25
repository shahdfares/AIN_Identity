using AIN.Core.Contracts.Repository;
using AIN.Core.Contracts.Services.Notifications;
using AIN.Core.Entities.Communities;
using AIN.Core.Entities.Notifications;

namespace AIN.Application.ServicesManager.Notifications
{
    public class NotificationServices(IUnitOfWork _unitOfWork) : INotificationServices
    {
        public async Task CreateMessageNotificationAsync(string senderId, Guid? communityId)
        {
            // 1. Get All Community Members Except Sender

            var communityMember = await _unitOfWork.GetRepository<CommunityMember, Guid>()
                .GetAllAsync(cm => cm.CommunityId == communityId && cm.UserId != senderId);

            // 2. Create Notification

          //  var notification = communityMember.Select(cm => new AppNotification
          //  {
          //      Id = Guid.NewGuid(),
          //      Title = "New Message",
          //      Content = $"{message.CreatedBy.UserName} Send a Message",
          //      UserId = cm.UserId,
          //      User = cm.User,
          //      CommunityMessageId = message.Id,
          //      CommunityMessage = message,
          //      IsRead = false,
          //      CreatedAt = DateTime.UtcNow,
          //  }).ToList();

          // await _unitOfWork.GetRepository<AppNotification, Guid>().AddRangeAsync(notification);
          //
          // await _unitOfWork.CompleteAsync();
        }
    }
}
