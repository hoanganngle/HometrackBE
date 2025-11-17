using BusinessObject.DTO.RoomItemPart;
using BusinessObject.Models;
using Repo.IRepository;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Service
{
    public class RoomItemPartService : IRoomItemPartService
    {
        private readonly IRoomItemPartRepository _partRepo;
        private readonly IRoomItemRepository _roomItemRepo;

        public RoomItemPartService(
            IRoomItemPartRepository partRepo,
            IRoomItemRepository roomItemRepo)
        {
            _partRepo = partRepo;
            _roomItemRepo = roomItemRepo;
        }

        private static RoomItemPartDto Map(RoomItemPart e) => new RoomItemPartDto
        {
            RoomItemPartId = e.RoomItemPartId,
            RoomItemId = e.RoomItemId,
            Name = e.Name,
            SubName = e.SubName,
            RoomItemType = e.RoomItemType,
            MaxSubItem = e.MaxSubItem
        };

        public async Task<List<RoomItemPartDto>> GetByRoomItemAsync(Guid roomItemId)
        {
            var list = await _partRepo.GetByRoomItemAsync(roomItemId);
            return list.Select(Map).ToList();
        }

        public async Task<RoomItemPartDto?> GetByIdAsync(Guid id)
        {
            var e = await _partRepo.GetByIdAsync(id);
            return e == null ? null : Map(e);
        }

        public async Task<RoomItemPartDto> CreateAsync(CreateRoomItemPartRequest request)
        {
            var existsRoomItem = await _roomItemRepo.ExistsAsync(request.RoomItemId);
            if (!existsRoomItem)
                throw new ArgumentException("RoomItem not found", nameof(request.RoomItemId));

            var e = new RoomItemPart
            {
                RoomItemId = request.RoomItemId,
                Name = request.Name.Trim(),
                SubName = request.SubName,
                RoomItemType = request.RoomItemType,
                MaxSubItem = request.MaxSubItem,
                CreatedAt = DateTime.UtcNow
            };

            e = await _partRepo.AddAsync(e);
            return Map(e);
        }

        public async Task<RoomItemPartDto?> UpdateAsync(Guid id, UpdateRoomItemPartRequest request)
        {
            var e = await _partRepo.GetByIdAsync(id);
            if (e == null) return null;

            if (!string.IsNullOrWhiteSpace(request.Name))
                e.Name = request.Name.Trim();
            if (request.SubName != null) e.SubName = request.SubName;
            if (request.RoomItemType != null) e.RoomItemType = request.RoomItemType;
            if (request.MaxSubItem.HasValue) e.MaxSubItem = request.MaxSubItem;

            e.UpdatedAt = DateTime.UtcNow;
            await _partRepo.UpdateAsync(e);
            return Map(e);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var e = await _partRepo.GetByIdAsync(id);
            if (e == null) return false;

            // (tuỳ bạn) có cho xoá khi đã có RoomItemPartInRoom chưa

            await _partRepo.DeleteAsync(e);
            return true;
        }
    }

}
