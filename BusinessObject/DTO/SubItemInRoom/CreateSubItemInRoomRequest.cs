using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.SubItemInRoom
{

    public class CreateSubItemInRoomRequest
    {
        public Guid RoomItemPartInRoomId { get; set; }
        public Guid SubItemId { get; set; }
        public string? Color { get; set; }     // override optional
        public string? State { get; set; }
    }
}
