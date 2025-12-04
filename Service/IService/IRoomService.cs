using BusinessObject.DTO.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface IRoomService
    {
        Task<RoomDto?> GetByIdAsync(Guid roomId);
        Task<List<RoomDto>> GetByFloorAsync(Guid floorId);
        Task<List<RoomDto>> GetByHouseAsync(Guid houseId);
        Task<RoomDto> CreateAsync(CreateRoomRequest request);
        Task<RoomDto?> UpdateAsync(Guid roomId, UpdateRoomRequest request);
        Task<bool> DeleteAsync(Guid roomId);
    }

}
