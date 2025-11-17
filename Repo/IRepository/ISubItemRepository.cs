using BusinessObject.DTO.RoomItem;
using BusinessObject.DTO.SubItem;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.IRepository
{
    public interface ISubItemRepository
    {
        Task<SubItem?> GetByIdAsync(Guid id);
        Task<List<SubItem>> GetAllAsync();
        Task<List<SubItem>> GetByTypeAsync(string subItemType);
        Task<SubItem> AddAsync(SubItem entity);
        Task UpdateAsync(SubItem entity);
        Task DeleteAsync(SubItem entity);
        Task<bool> ExistsAsync(Guid id);

        // check xem SubItem đang được dùng ở SubItemInRoom hay chưa
        Task<bool> IsInUseAsync(Guid id);
    }


}
