using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.IRepository
{
    public interface IRoomItemPartRepository
    {
        Task<RoomItemPart?> GetByIdAsync(Guid id);
        Task<List<RoomItemPart>> GetByRoomItemAsync(Guid roomItemId);
        Task<RoomItemPart> AddAsync(RoomItemPart entity);
        Task UpdateAsync(RoomItemPart entity);
        Task DeleteAsync(RoomItemPart entity);
        Task<bool> ExistsAsync(Guid id);
    }

}
