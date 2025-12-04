using BusinessObject.DTO.SubItemInRoom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface ISubItemInRoomService
    {
        Task<List<SubItemInRoomDto>> GetByPartAsync(Guid roomItemPartInRoomId);
        Task<SubItemInRoomDto?> GetByIdAsync(Guid id);
        Task<SubItemInRoomDto> CreateAsync(CreateSubItemInRoomRequest request);
        Task<SubItemInRoomDto?> UpdateAsync(Guid id, UpdateSubItemInRoomRequest request);
        Task<bool> DeleteAsync(Guid id);
    }

}
