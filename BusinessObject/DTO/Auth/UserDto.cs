using BusinessObject.DTO.House;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.Auth
{
    public class UserDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public long RoleId { get; set; }
        public string RoleName { get; set; }

        public string? PictureProfile { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Phone { get; set; }
        public bool? Status { get; set; }
        public bool? IsPremium { get; set; }
        public bool? IsEmailVerified { get; set; }

        public Guid? PlanId { get; set; }

        public List<HouseResponseDto> Houses { get; set; } = new List<HouseResponseDto>();
    }

}
