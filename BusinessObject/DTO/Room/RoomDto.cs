using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Room
{
    public class RoomDto
    {
        public Guid RoomId { get; set; }
        public Guid FloorId { get; set; }
        public string Name { get; set; } = default!;
        public string? Type { get; set; }
    }
}
