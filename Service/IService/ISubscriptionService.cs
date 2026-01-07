using BusinessObject.DTO.Order;
using BusinessObject.DTO.SubScription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface ISubscriptionService
    {
        Task<CancelSubscriptionResult> CancelByUserAsync(Guid userId);
        Task<int> DeactivateInvalidSubscriptionsAsync();
        Task<bool> SendInviteAsync(SendSubscriptionInviteRequest request, Guid userId);

        Task<(bool created, Guid subscriptionId)> AddSubscriptionAsync(AddSubscriptionRequest req);
    }
}
