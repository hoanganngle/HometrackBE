using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    [Table("SubItem")]
    public class SubItem
    {
        public Guid SubItemId { get; set; }
        public string SubItemType { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public float? SortOrder { get; set; }
        public string? Color { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<SubItemInRoom> SubItemsInRoom { get; set; } = new List<SubItemInRoom>();
    }


}
