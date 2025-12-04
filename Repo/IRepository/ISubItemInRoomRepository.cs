using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.IRepository
{
    public interface ISubItemInRoomRepository
    {
        Task<List<SubItemInRoom>> GetByPartAsync(Guid roomItemPartInRoomId);
        Task<SubItemInRoom?> GetByIdAsync(Guid id);
        Task<SubItemInRoom> AddAsync(SubItemInRoom entity);
        Task UpdateAsync(SubItemInRoom entity);
        Task DeleteAsync(SubItemInRoom entity);
        Task<bool> ExistsAsync(Guid id);
        Task<bool> ExistsForPartAsync(Guid roomItemPartInRoomId, Guid subItemId);
    }

}
