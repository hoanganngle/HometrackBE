using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItemPartInRoom
{
    public class RoomItemPartInRoomDtoReponse
    {
        public Guid RoomItemPartInRoomId { get; set; }
        public Guid RoomItemInRoomId { get; set; }
        public Guid RoomItemPartId { get; set; }
        public string Name { get; set; } = default!;
        public string? SubName { get; set; }
        public string? State { get; set; }
    }
}
