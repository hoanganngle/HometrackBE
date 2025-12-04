using BusinessObject.Models;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using Repo.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.Repository
{
    public class RoomRepository : IRoomRepository
    {
        private readonly HomeTrackDBContext _context;

        public RoomRepository(HomeTrackDBContext context)
        {
            _context = context;
        }

        public async Task<Room?> GetByIdAsync(Guid roomId)
        {
            return await _context.Rooms
                .FirstOrDefaultAsync(r => r.RoomId == roomId);
        }

        public async Task<List<Room>> GetByFloorAsync(Guid floorId)
        {
            return await _context.Rooms
                .AsNoTracking()
                .Where(r => r.FloorId == floorId)
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<List<Room>> GetByHouseAsync(Guid houseId)
        {
            return await _context.Rooms
                .AsNoTracking()
                .Where(r => r.Floor != null && r.Floor.HouseId == houseId)
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<Room> AddAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task UpdateAsync(Room room)
        {
            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Room room)
        {
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid roomId)
        {
            return await _context.Rooms.AnyAsync(r => r.RoomId == roomId);
        }

        // NEW
        public async Task<bool> FloorExistsAsync(Guid floorId)
        {
            return await _context.Floors.AnyAsync(f => f.FloorId == floorId);
        }

        // OPTIONAL: nếu dùng rule không cho xoá khi còn RoomItemInRoom
        public async Task<bool> IsInUseAsync(Guid roomId)
        {
            return await _context.RoomItemInRooms
                .AnyAsync(rir => rir.RoomId == roomId);
        }

        public async Task<Guid?> GetDefaultRoomForUserAsync(Guid userId, CancellationToken ct)
        {
            var room = await _context.Rooms
                .Where(r => r.Floor.House.UserId == userId)
                .OrderBy(r => r.CreatedAt)
                .FirstOrDefaultAsync(ct);

            return room?.RoomId;
        }

    }

}
