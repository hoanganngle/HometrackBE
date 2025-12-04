using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItem
{
    public class UpdateRoomItemRequest
    {
        public string? Item { get; set; }
        public string? SubName { get; set; }
        public string? RoomType { get; set; }
        public int? DefaultX { get; set; }
        public int? DefaultY { get; set; }
    }
}
