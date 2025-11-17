using BusinessObject.DTO.RoomItemInRoom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface IRoomItemInRoomService
    {
        Task<RoomItemInRoomDto?> GetByIdAsync(Guid id);
        Task<List<RoomItemInRoomDto>> GetByRoomAsync(Guid roomId);
        Task<RoomItemInRoomDto> CreateAsync(CreateRoomItemInRoomRequest request);
        Task<RoomItemInRoomDto?> UpdateAsync(Guid id, UpdateRoomItemInRoomRequest request);
        Task<bool> DeleteAsync(Guid id);
    }

}
