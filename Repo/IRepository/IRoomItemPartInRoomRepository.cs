using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.IRepository
{
    public interface IRoomItemPartInRoomRepository
    {
        Task<List<RoomItemPartInRoom>> GetByRoomItemInRoomAsync(Guid roomItemInRoomId);
        Task<RoomItemPartInRoom?> GetByIdAsync(Guid id);
        Task AddRangeAsync(IEnumerable<RoomItemPartInRoom> entities);
        Task UpdateAsync(RoomItemPartInRoom entity);
        Task DeleteAsync(RoomItemPartInRoom entity);
    }

}
