using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.SubItemInRoom
{
    public class SubItemInRoomDto
    {
        public Guid SubItemInRoomId { get; set; }
        public Guid RoomItemPartInRoomId { get; set; }
        public Guid SubItemId { get; set; }
        public string Name { get; set; } = default!;   // copy từ template
        public string? ImageUrl { get; set; }
        public string? Color { get; set; }             // override được
        public string? State { get; set; }             // trạng thái trong room
    }
}
