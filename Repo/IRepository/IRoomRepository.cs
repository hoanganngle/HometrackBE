using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.IRepository
{
    public interface IRoomRepository
    {
        Task<Room?> GetByIdAsync(Guid roomId);
        Task<List<Room>> GetByFloorAsync(Guid floorId);
        Task<List<Room>> GetByHouseAsync(Guid houseId);
        Task<Room> AddAsync(Room room);
        Task UpdateAsync(Room room);
        Task DeleteAsync(Room room);
        Task<bool> ExistsAsync(Guid roomId);

        // NEW: check floor tồn tại
        Task<bool> FloorExistsAsync(Guid floorId);

        // OPTIONAL: sau này nếu cần rule không xoá Room khi còn RoomItemInRoom
        Task<bool> IsInUseAsync(Guid roomId);

        Task<Guid?> GetDefaultRoomForUserAsync(Guid userId, CancellationToken ct);
    }


}
