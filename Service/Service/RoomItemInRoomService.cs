using BusinessObject.DTO.RoomItemInRoom;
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
    public class RoomItemInRoomService : IRoomItemInRoomService
    {
        private readonly IRoomItemInRoomRepository _roomItemInRoomRepo;
        private readonly IRoomRepository _roomRepo;
        private readonly IRoomItemRepository _roomItemRepo;

        public RoomItemInRoomService(
            IRoomItemInRoomRepository roomItemInRoomRepo,
            IRoomRepository roomRepo,
            IRoomItemRepository roomItemRepo)
        {
            _roomItemInRoomRepo = roomItemInRoomRepo;
            _roomRepo = roomRepo;
            _roomItemRepo = roomItemRepo;
        }

        private static RoomItemInRoomDto MapToDto(RoomItemInRoom e) => new RoomItemInRoomDto
        {
            RoomItemInRoomId = e.RoomItemInRoomId,
            RoomId = e.RoomId,
            RoomItemId = e.RoomItemId,
            X = e.X,
            Y = e.Y
        };

        public async Task<RoomItemInRoomDto?> GetByIdAsync(Guid id)
        {
            var entity = await _roomItemInRoomRepo.GetByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<List<RoomItemInRoomDto>> GetByRoomAsync(Guid roomId)
        {
            var list = await _roomItemInRoomRepo.GetByRoomAsync(roomId);
            return list.Select(MapToDto).ToList();
        }

        public async Task<RoomItemInRoomDto> CreateAsync(CreateRoomItemInRoomRequest request)
        {
            // 1. Validate Room
            var roomExists = await _roomRepo.ExistsAsync(request.RoomId);
            if (!roomExists)
                throw new ArgumentException("Room not found", nameof(request.RoomId));

            // 2. Validate RoomItem template
            var itemExists = await _roomItemRepo.ExistsAsync(request.RoomItemId);
            if (!itemExists)
                throw new ArgumentException("RoomItem not found", nameof(request.RoomItemId));

            // 3. Check duplicate cùng RoomId + RoomItemId
            var already = await _roomItemInRoomRepo.ExistsInRoomAsync(
                request.RoomId, request.RoomItemId);
            if (already)
            {
                throw new InvalidOperationException(
                    "Room đã chứa RoomItem này, không thể thêm trùng.");
            }

            // 4. Tạo instance
            var entity = new RoomItemInRoom
            {
                RoomId = request.RoomId,
                RoomItemId = request.RoomItemId,
                X = request.X,
                Y = request.Y,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _roomItemInRoomRepo.AddAsync(entity);

            return MapToDto(entity);
        }

        public async Task<RoomItemInRoomDto?> UpdateAsync(
            Guid id, UpdateRoomItemInRoomRequest request)
        {
            var entity = await _roomItemInRoomRepo.GetByIdAsync(id);
            if (entity == null) return null;

            if (request.X.HasValue)
                entity.X = request.X;

            if (request.Y.HasValue)
                entity.Y = request.Y;

            entity.UpdatedAt = DateTime.UtcNow;

            await _roomItemInRoomRepo.UpdateAsync(entity);
            return MapToDto(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _roomItemInRoomRepo.GetByIdAsync(id);
            if (entity == null) return false;


            await _roomItemInRoomRepo.DeleteAsync(entity);
            return true;
        }
    }

}
