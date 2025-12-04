using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItemPart
{
    public class RoomItemPartDtoReponse
    {
        public Guid RoomItemPartId { get; set; }
        public Guid RoomItemPartInRoomId { get; set; }
        public Guid RoomItemId { get; set; }
        public string Name { get; set; } = default!;
        public string? SubName { get; set; }
        public string? RoomItemType { get; set; }
        public float? MaxSubItem { get; set; }
    }
}
