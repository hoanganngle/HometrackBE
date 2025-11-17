using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItemPart
{
    public class UpdateRoomItemPartRequest
    {
        public string? Name { get; set; }
        public string? SubName { get; set; }
        public string? RoomItemType { get; set; }
        public int? MaxSubItem { get; set; }
    }
}
