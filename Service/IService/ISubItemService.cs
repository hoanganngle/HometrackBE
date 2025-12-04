using BusinessObject.DTO.RoomItem;
using BusinessObject.DTO.SubItem;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface ISubItemService
    {
        Task<List<SubItemDto>> GetAllAsync(string? subItemType = null);
        Task<SubItemDto?> GetByIdAsync(Guid id);
        Task<SubItemDto> CreateAsync(CreateSubItemRequest request);
        Task<SubItemDto?> UpdateAsync(Guid id, UpdateSubItemRequest request);
        Task<bool> DeleteAsync(Guid id);
    }


}
