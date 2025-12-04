using BusinessObject.DTO.RoomItemPartInRoom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface IRoomItemPartInRoomService
    {
        Task<List<RoomItemPartInRoomDtoReponse>> GetByRoomItemInRoomAsync(Guid roomItemInRoomId);
        Task<RoomItemPartInRoomDto?> GetByIdAsync(Guid id);
        Task<RoomItemPartInRoomDto?> UpdateAsync(Guid id, UpdateRoomItemPartInRoomRequest request);
        Task<bool> DeleteAsync(Guid id);

        Task<RoomItemPartInRoomDto> CreateAsync(CreateRoomItemPartInRoomRequest req);
    }

}
