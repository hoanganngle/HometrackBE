using BusinessObject.DTO.RoomItemPart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface IRoomItemPartService
    {
        Task<List<RoomItemPartDto>> GetByRoomItemAsync(Guid roomItemId);
        Task<RoomItemPartDto?> GetByIdAsync(Guid id);
        Task<RoomItemPartDto> CreateAsync(CreateRoomItemPartRequest request);
        Task<RoomItemPartDto?> UpdateAsync(Guid id, UpdateRoomItemPartRequest request);
        Task<bool> DeleteAsync(Guid id);
    }

}
