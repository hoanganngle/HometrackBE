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
    public class HouseRepository : IHouseRepository
    {
        private readonly HomeTrackDBContext _context;

        public HouseRepository(HomeTrackDBContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<House>> GetByUserIdAsync(Guid userId)
            => await _context.Houses
                .Where(h => h.UserId == userId)
                .Include(h => h.User)
                .ToListAsync();

        public async Task<House?> GetByIdAsync(Guid id)
            => await _context.Houses.Include(h => h.User)
                .FirstOrDefaultAsync(h => h.HouseId == id);

        public async Task AddAsync(House house)
        {
            await _context.Houses.AddAsync(house);
        }

        public async Task UpdateAsync(House house)
        {
            _context.Houses.Update(house);
        }

        public async Task DeleteAsync(House house)
        {
            _context.Houses.Remove(house);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
