using BusinessObject.DTO.RoomItem;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface IRoomItemService
    {
        Task<List<RoomItemDto>> GetAllAsync();
        Task<RoomItemDto?> GetByIdAsync(Guid id);
        Task<RoomItemDto> CreateAsync(CreateRoomItemRequest request);
        Task<RoomItemDto?> UpdateAsync(Guid id, UpdateRoomItemRequest request);
        Task<bool> DeleteAsync(Guid id);

        Task<List<RoomItemDto>> CreateManyAsync(IEnumerable<CreateRoomItemRequest> requests);
    }

}
