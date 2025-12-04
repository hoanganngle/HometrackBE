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
    public class RoomItemPartInRoomRepository : IRoomItemPartInRoomRepository
    {
        private readonly HomeTrackDBContext _context;

        public RoomItemPartInRoomRepository(HomeTrackDBContext context)
        {
            _context = context;
        }

        public async Task<List<RoomItemPartInRoom>> GetByRoomItemInRoomAsync(Guid roomItemInRoomId)
        {
            return await _context.RoomItemPartInRooms
                .AsNoTracking()
                .Where(x => x.RoomItemInRoomId == roomItemInRoomId)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<RoomItemPartInRoom?> GetByIdAsync(Guid id)
        {
            return await _context.RoomItemPartInRooms
                .FirstOrDefaultAsync(x => x.RoomItemPartInRoomId == id);
        }

        public async Task AddRangeAsync(IEnumerable<RoomItemPartInRoom> entities)
        {
            _context.RoomItemPartInRooms.AddRange(entities);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RoomItemPartInRoom entity)
        {
            _context.RoomItemPartInRooms.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(RoomItemPartInRoom entity)
        {
            _context.RoomItemPartInRooms.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

}
