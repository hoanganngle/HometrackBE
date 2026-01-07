using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.SubScription
{
    public class SendSubscriptionInviteRequest
    {
        public string Email { get; set; } = string.Empty;

        // URL muốn chuyển đến sau khi confirm
        public string RedirectUrl { get; set; } = string.Empty;

        public Guid PlanId { get; set; }
    }

}
