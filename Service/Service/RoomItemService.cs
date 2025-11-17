using BusinessObject.DTO.RoomItem;
using BusinessObject.Models;
using DataAccess;
using Repo.IRepository;
using Service.Exceptions;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Service
{
    public class RoomItemService : IRoomItemService
    {
        private readonly IRoomItemRepository _roomItemRepo;

        public RoomItemService(IRoomItemRepository roomItemRepo)
        {
            _roomItemRepo = roomItemRepo;
        }

        private static RoomItemDto MapToDto(RoomItem e) => new RoomItemDto
        {
            RoomItemId = e.RoomItemId,
            Item = e.Item,
            SubName = e.SubName,
            RoomType = e.RoomType,
            DefaultX = e.DefaultX,
            DefaultY = e.DefaultY
        };

        public async Task<List<RoomItemDto>> GetAllAsync()
        {
            var list = await _roomItemRepo.GetAllAsync();
            return list.Select(MapToDto).ToList();
        }

        public async Task<RoomItemDto?> GetByIdAsync(Guid id)
        {
            var entity = await _roomItemRepo.GetByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<RoomItemDto> CreateAsync(CreateRoomItemRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Item))
                throw new ArgumentException("Item is required", nameof(request.Item));

            var entity = new RoomItem
            {
                Item = request.Item.Trim(),
                SubName = request.SubName,
                RoomType = request.RoomType,
                DefaultX = request.DefaultX,
                DefaultY = request.DefaultY,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _roomItemRepo.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task<RoomItemDto?> UpdateAsync(Guid id, UpdateRoomItemRequest request)
        {
            var entity = await _roomItemRepo.GetByIdAsync(id);
            if (entity == null) return null;

            if (!string.IsNullOrWhiteSpace(request.Item))
                entity.Item = request.Item.Trim();

            if (request.SubName != null)
                entity.SubName = request.SubName;

            if (request.RoomType != null)
                entity.RoomType = request.RoomType;

            if (request.DefaultX.HasValue)
                entity.DefaultX = request.DefaultX;

            if (request.DefaultY.HasValue)
                entity.DefaultY = request.DefaultY;

            entity.UpdatedAt = DateTime.UtcNow;

            await _roomItemRepo.UpdateAsync(entity);
            return MapToDto(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _roomItemRepo.GetByIdAsync(id);
            if (entity == null) return false;

            // call repo để check đang dùng
            var inUse = await _roomItemRepo.IsInUseAsync(id);
            if (inUse)
            {
                throw new InvalidOperationException(
                    "RoomItem đang được sử dụng trong Room, không thể xoá.");
            }

            await _roomItemRepo.DeleteAsync(entity);
            return true;
        }

        public async Task<List<RoomItemDto>> CreateManyAsync(IEnumerable<CreateRoomItemRequest> requests)
        {
            if (requests == null)
                throw new ArgumentNullException(nameof(requests));

            var result = new List<RoomItemDto>();

            // Tận dụng lại logic CreateAsync cho từng phần tử
            foreach (var req in requests)
            {
                // Tuỳ bạn: có thể skip null, hoặc throw
                if (req == null) continue;

                var dto = await CreateAsync(req);
                result.Add(dto);
            }

            return result;
        }
    }
}
