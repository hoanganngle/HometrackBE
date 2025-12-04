using BusinessObject.DTO.RoomItemInRoom;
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
    public class RoomItemInRoomRepository : IRoomItemInRoomRepository
    {
        private readonly HomeTrackDBContext _context;

        public RoomItemInRoomRepository(HomeTrackDBContext context)
        {
            _context = context;
        }

        public async Task<RoomItemInRoom?> GetByIdAsync(Guid id)
        {
            return await _context.RoomItemInRooms
                .FirstOrDefaultAsync(x => x.RoomItemInRoomId == id);
        }

        public async Task<List<RoomItemInRoom>> GetByRoomAsync(Guid roomId)
        {
            return await _context.RoomItemInRooms
                .AsNoTracking()
                .Where(x => x.RoomId == roomId)
                .OrderBy(x => x.RoomItemId)
                .ToListAsync();
        }

        public async Task<RoomItemInRoom> AddAsync(RoomItemInRoom entity)
        {
            _context.RoomItemInRooms.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(RoomItemInRoom entity)
        {
            _context.RoomItemInRooms.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(RoomItemInRoom entity)
        {
            _context.RoomItemInRooms.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.RoomItemInRooms
                .AnyAsync(x => x.RoomItemInRoomId == id);
        }

        public async Task<bool> ExistsInRoomAsync(Guid roomId, Guid roomItemId)
        {
            return await _context.RoomItemInRooms
                .AnyAsync(x => x.RoomId == roomId && x.RoomItemId == roomItemId);
        }

        public async Task<List<RoomItemInRoomToolDto>> GetItemsInRoomAsync(Guid roomId, CancellationToken ct)
        {
            return await _context.RoomItemInRooms
                .Where(rir => rir.RoomId == roomId)
                .Select(rir => new RoomItemInRoomToolDto
                {
                    RoomItemInRoomId = rir.RoomItemInRoomId,
                    RoomItemId = rir.RoomItemId,
                    Name = rir.RoomItem.Item,
                    SubName = rir.RoomItem.SubName,
                    X = rir.X,
                    Y = rir.Y
                })
                .ToListAsync(ct);
        }

        public async Task UpdatePositionAsync(Guid roomId, Guid roomItemId, float x, float y, CancellationToken ct)
        {
            var placement = await _context.RoomItemInRooms
                .FirstOrDefaultAsync(r => r.RoomId == roomId && r.RoomItemId == roomItemId, ct);

            if (placement == null)
                throw new InvalidOperationException("Không tìm thấy RoomItemInRoom tương ứng.");

            placement.X = x;
            placement.Y = y;
            placement.UpdatedAt = DateTime.UtcNow;
        }

        public Task SaveChangesAsync(CancellationToken ct)
            => _context.SaveChangesAsync(ct);

    }

}
