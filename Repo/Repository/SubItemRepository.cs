using BusinessObject.DTO.RoomItem;
using BusinessObject.DTO.SubItem;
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
    public class SubItemRepository : ISubItemRepository
    {
        private readonly HomeTrackDBContext _context;

        public SubItemRepository(HomeTrackDBContext context)
        {
            _context = context;
        }

        public async Task<SubItem?> GetByIdAsync(Guid id)
        {
            return await _context.SubItems
                .FirstOrDefaultAsync(x => x.SubItemId == id);
        }

        public async Task<List<SubItem>> GetAllAsync()
        {
            return await _context.SubItems
                .AsNoTracking()
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<List<SubItem>> GetByTypeAsync(string subItemType)
        {
            return await _context.SubItems
                .AsNoTracking()
                .Where(x => x.SubItemType == subItemType)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<SubItem> AddAsync(SubItem entity)
        {
            _context.SubItems.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(SubItem entity)
        {
            _context.SubItems.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(SubItem entity)
        {
            _context.SubItems.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.SubItems
                .AnyAsync(x => x.SubItemId == id);
        }

        public async Task<bool> IsInUseAsync(Guid id)
        {
            return await _context.SubItemsInRoom
                .AnyAsync(x => x.SubItemId == id);
        }
    }

}
