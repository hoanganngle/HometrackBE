using BusinessObject.DTO.RoomItemInRoom;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.IRepository
{
    public interface IRoomItemInRoomRepository
    {
        Task<RoomItemInRoom?> GetByIdAsync(Guid id);
        Task<List<RoomItemInRoom>> GetByRoomAsync(Guid roomId);
        Task<RoomItemInRoom> AddAsync(RoomItemInRoom entity);
        Task UpdateAsync(RoomItemInRoom entity);
        Task DeleteAsync(RoomItemInRoom entity);
        Task<bool> ExistsAsync(Guid id);

        // check đã tồn tại 1 RoomItem này trong Room đó chưa
        Task<bool> ExistsInRoomAsync(Guid roomId, Guid roomItemId);

        Task<List<RoomItemInRoomToolDto>> GetItemsInRoomAsync(Guid roomId, CancellationToken ct);

        // Cập nhật toạ độ theo (RoomId, RoomItemId) như diagram (unique index)
        Task UpdatePositionAsync(Guid roomId, Guid roomItemId, float x,float y, CancellationToken ct);

        Task SaveChangesAsync(CancellationToken ct);
    }

}
