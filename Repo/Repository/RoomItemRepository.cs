using BusinessObject.DTO.RoomItem;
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
    public class RoomItemRepository : IRoomItemRepository
    {
        private readonly HomeTrackDBContext _context;

        public RoomItemRepository(HomeTrackDBContext context)
        {
            _context = context;
        }

        public async Task<RoomItem?> GetByIdAsync(Guid id)
        {
            // tracking, dùng cho cả đọc & update/delete luôn cho đơn giản
            return await _context.RoomItems
                .FirstOrDefaultAsync(x => x.RoomItemId == id);
        }

        public async Task<List<RoomItem>> GetAllAsync()
        {
            return await _context.RoomItems
                .AsNoTracking()
                .OrderBy(x => x.Item)
                .ToListAsync();
        }

        public async Task<RoomItem> AddAsync(RoomItem item)
        {
            _context.RoomItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task UpdateAsync(RoomItem item)
        {
            _context.RoomItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(RoomItem item)
        {
            _context.RoomItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.RoomItems.AnyAsync(x => x.RoomItemId == id);
        }

        // NEW
        public async Task<bool> IsInUseAsync(Guid id)
        {
            return await _context.RoomItemInRooms
                .AnyAsync(rir => rir.RoomItemId == id);
        }
    }


}
