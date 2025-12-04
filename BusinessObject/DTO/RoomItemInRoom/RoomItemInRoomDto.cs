using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItemInRoom
{
    public class RoomItemInRoomDto
    {
        public Guid RoomItemInRoomId { get; set; }
        public Guid RoomId { get; set; }
        public Guid RoomItemId { get; set; }
        public float? X { get; set; }   // sửa kiểu theo entity thật (int/float/decimal)
        public float? Y { get; set; }
    }
}
