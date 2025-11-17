using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItemPartInRoom
{
    public class CreateRoomItemPartInRoomRequest
    {
        public Guid RoomItemInRoomId { get; set; }
        public Guid RoomItemPartId { get; set; }
        public string? Name { get; set; }        // nếu null thì lấy từ template
        public string? SubName { get; set; }     // nếu null thì lấy từ template
        public string? State { get; set; }
    }
}
