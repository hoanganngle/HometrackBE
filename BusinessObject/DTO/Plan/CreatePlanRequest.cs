using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Plan
{
    public class CreatePlanRequest
    {
        [Required, MaxLength(100)]
        public string Code { get; set; } = default!;

        [Required, MaxLength(255)]
        public string Name { get; set; } = default!;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
