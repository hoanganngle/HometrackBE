using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    [Table("Room")]
    public class Room
    {
        public Guid RoomId { get; set; }
        public Guid FloorId { get; set; }
        public string Name { get; set; } = default!;
        public string Type { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Floor Floor { get; set; } = default!;
        public ICollection<RoomItemInRoom> RoomItemInRooms { get; set; } = new List<RoomItemInRoom>();
    }

}
