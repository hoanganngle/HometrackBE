using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.House
{
    public class HouseRequestDto
    {
        public string Name { get; set; }
        public string? Address { get; set; }
        public IFormFile? Images { get; set; }
    }
}
