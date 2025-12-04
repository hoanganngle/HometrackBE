using BusinessObject.DTO.Room;
using BusinessObject.Models;
using DataAccess;
using Repo.IRepository;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Service
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepo;

        public RoomService(IRoomRepository roomRepo)
        {
            _roomRepo = roomRepo;
        }

        private static RoomDto MapToDto(Room r) => new RoomDto
        {
            RoomId = r.RoomId,
            FloorId = r.FloorId,
            Name = r.Name,
            Type = r.Type
        };

        public async Task<RoomDto?> GetByIdAsync(Guid roomId)
        {
            var room = await _roomRepo.GetByIdAsync(roomId);
            return room == null ? null : MapToDto(room);
        }

        public async Task<List<RoomDto>> GetByFloorAsync(Guid floorId)
        {
            var rooms = await _roomRepo.GetByFloorAsync(floorId);
            return rooms.Select(MapToDto).ToList();
        }

        public async Task<List<RoomDto>> GetByHouseAsync(Guid houseId)
        {
            var rooms = await _roomRepo.GetByHouseAsync(houseId);
            return rooms.Select(MapToDto).ToList();
        }

        public async Task<RoomDto> CreateAsync(CreateRoomRequest request)
        {
            // validate Floor tồn tại -> hỏi repo
            var floorExists = await _roomRepo.FloorExistsAsync(request.FloorId);
            if (!floorExists)
            {
                throw new ArgumentException("Floor not found", nameof(request.FloorId));
            }

            var room = new Room
            {
                FloorId = request.FloorId,
                Name = request.Name.Trim(),
                Type = request.Type,
                CreatedAt = DateTime.UtcNow
            };

            room = await _roomRepo.AddAsync(room);
            return MapToDto(room);
        }

        public async Task<RoomDto?> UpdateAsync(Guid roomId, UpdateRoomRequest request)
        {
            var room = await _roomRepo.GetByIdAsync(roomId);
            if (room == null) return null;

            if (!string.IsNullOrWhiteSpace(request.Name))
                room.Name = request.Name.Trim();

            if (request.Type != null)
                room.Type = request.Type;

            room.UpdatedAt = DateTime.UtcNow;

            await _roomRepo.UpdateAsync(room);
            return MapToDto(room);
        }

        public async Task<bool> DeleteAsync(Guid roomId)
        {
            var room = await _roomRepo.GetByIdAsync(roomId);
            if (room == null) return false;

            // Nếu muốn cứng hơn:
            // var inUse = await _roomRepo.IsInUseAsync(roomId);
            // if (inUse)
            //     throw new InvalidOperationException("Room đang có RoomItem, không thể xoá.");

            await _roomRepo.DeleteAsync(room);
            return true;
        }
    }

}
