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
    public class RoomItemPartRepository : IRoomItemPartRepository
    {
        private readonly HomeTrackDBContext _context;

        public RoomItemPartRepository(HomeTrackDBContext context)
        {
            _context = context;
        }

        public async Task<RoomItemPart?> GetByIdAsync(Guid id)
        {
            return await _context.RoomItemParts
                .FirstOrDefaultAsync(x => x.RoomItemPartId == id);
        }

        public async Task<List<RoomItemPart>> GetByRoomItemAsync(Guid roomItemId)
        {
            return await _context.RoomItemParts
                .AsNoTracking()
                .Where(x => x.RoomItemId == roomItemId)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<RoomItemPart> AddAsync(RoomItemPart entity)
        {
            _context.RoomItemParts.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(RoomItemPart entity)
        {
            _context.RoomItemParts.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(RoomItemPart entity)
        {
            _context.RoomItemParts.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.RoomItemParts
                .AnyAsync(x => x.RoomItemPartId == id);
        }
    }

}
