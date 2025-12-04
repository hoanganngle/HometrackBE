using BusinessObject.DTO.RoomItem;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.IRepository
{
    public interface IRoomItemRepository
    {
        Task<RoomItem?> GetByIdAsync(Guid id);
        Task<List<RoomItem>> GetAllAsync();
        Task<RoomItem> AddAsync(RoomItem item);
        Task UpdateAsync(RoomItem item);
        Task DeleteAsync(RoomItem item);
        Task<bool> ExistsAsync(Guid id);

        // NEW: kiểm tra RoomItem đang được dùng trong Room hay không
        Task<bool> IsInUseAsync(Guid id);
    }


}
