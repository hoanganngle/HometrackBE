using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItem
{
    public class RoomItemDto
    {
        public Guid RoomItemId { get; set; }
        public string Item { get; set; } = default!;
        public string? SubName { get; set; }
        public string? RoomType { get; set; }    // hoặc int nếu bạn dùng enum
        public float? DefaultX { get; set; }       // chỉnh theo entity thật
        public float? DefaultY { get; set; }
    }
}
