using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.SubScription
{
    public class AddSubscriptionRequest
    {
        public string Email { get; set; } = string.Empty;
        public Guid PlanId { get; set; }
    }

}
