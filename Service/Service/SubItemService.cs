using BusinessObject.DTO.RoomItem;
using BusinessObject.DTO.SubItem;
using BusinessObject.Models;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using Repo.IRepository;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Service
{
    public class SubItemService : ISubItemService
    {
        private readonly ISubItemRepository _repo;

        public SubItemService(ISubItemRepository repo)
        {
            _repo = repo;
        }

        private static SubItemDto Map(SubItem e) => new SubItemDto
        {
            SubItemId = e.SubItemId,
            SubItemType = e.SubItemType,
            Name = e.Name,
            ImageUrl = e.ImageUrl,
            SortOrder = e.SortOrder,
            Color = e.Color,
            Description = e.Description
        };

        public async Task<List<SubItemDto>> GetAllAsync(string? subItemType = null)
        {
            List<SubItem> list;
            if (!string.IsNullOrWhiteSpace(subItemType))
                list = await _repo.GetByTypeAsync(subItemType);
            else
                list = await _repo.GetAllAsync();

            return list.Select(Map).ToList();
        }

        public async Task<SubItemDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : Map(entity);
        }

        public async Task<SubItemDto> CreateAsync(CreateSubItemRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SubItemType))
                throw new ArgumentException("SubItemType is required", nameof(request.SubItemType));
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Name is required", nameof(request.Name));

            var entity = new SubItem
            {
                SubItemType = request.SubItemType.Trim(),
                Name = request.Name.Trim(),
                ImageUrl = request.ImageUrl,
                SortOrder = request.SortOrder,
                Color = request.Color,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.AddAsync(entity);
            return Map(entity);
        }

        public async Task<SubItemDto?> UpdateAsync(Guid id, UpdateSubItemRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;

            if (!string.IsNullOrWhiteSpace(request.SubItemType))
                entity.SubItemType = request.SubItemType.Trim();
            if (!string.IsNullOrWhiteSpace(request.Name))
                entity.Name = request.Name.Trim();
            if (request.ImageUrl != null)
                entity.ImageUrl = request.ImageUrl;
            if (request.SortOrder.HasValue)
                entity.SortOrder = request.SortOrder;
            if (request.Color != null)
                entity.Color = request.Color;
            if (request.Description != null)
                entity.Description = request.Description;

            entity.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity);
            return Map(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            var inUse = await _repo.IsInUseAsync(id);
            if (inUse)
                throw new InvalidOperationException("SubItem đang được dùng trong room, không thể xoá.");

            await _repo.DeleteAsync(entity);
            return true;
        }
    }


}
