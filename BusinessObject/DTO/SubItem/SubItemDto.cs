using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.SubItem
{
    public class SubItemDto
    {
        public Guid SubItemId { get; set; }
        public string SubItemType { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public float? SortOrder { get; set; }
        public string? Color { get; set; }
        public string? Description { get; set; }
    }
}
