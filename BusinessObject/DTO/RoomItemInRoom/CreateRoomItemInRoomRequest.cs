using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItemInRoom
{
    public class CreateRoomItemInRoomRequest
    {
        public Guid RoomId { get; set; }
        public Guid RoomItemId { get; set; }
        public float? X { get; set; }
        public float? Y { get; set; }
    }

}
