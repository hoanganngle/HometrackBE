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
    public class SubItemInRoomRepository : ISubItemInRoomRepository
    {
        private readonly HomeTrackDBContext _context;

        public SubItemInRoomRepository(HomeTrackDBContext context)
        {
            _context = context;
        }

        public async Task<List<SubItemInRoom>> GetByPartAsync(Guid roomItemPartInRoomId)
        {
            return await _context.SubItemsInRoom
                .AsNoTracking()
                .Where(x => x.RoomItemPartInRoomId == roomItemPartInRoomId)
                .OrderBy(x => x.SubItemId)
                .ToListAsync();
        }

        public async Task<SubItemInRoom?> GetByIdAsync(Guid id)
        {
            return await _context.SubItemsInRoom
                .FirstOrDefaultAsync(x => x.SubItemInRoomId == id);
        }

        public async Task<SubItemInRoom> AddAsync(SubItemInRoom entity)
        {
            _context.SubItemsInRoom.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(SubItemInRoom entity)
        {
            _context.SubItemsInRoom.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(SubItemInRoom entity)
        {
            _context.SubItemsInRoom.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.SubItemsInRoom
                .AnyAsync(x => x.SubItemInRoomId == id);
        }

        public async Task<bool> ExistsForPartAsync(Guid roomItemPartInRoomId, Guid subItemId)
        {
            return await _context.SubItemsInRoom
                .AnyAsync(x => x.RoomItemPartInRoomId == roomItemPartInRoomId
                            && x.SubItemId == subItemId);
        }
    }

}
