using BusinessObject.DTO.House;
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
    public class HouseService : IHouseService
    {
        private readonly IHouseRepository _houseRepository;

        public HouseService(IHouseRepository houseRepository)
        {
            _houseRepository = houseRepository;
        }


        public async Task<IEnumerable<HouseResponseDto>> GetByUserIdAsync(Guid userId)
        {
            var houses = await _houseRepository.GetByUserIdAsync(userId);
            return houses.Any()
                ? houses.Select(MapToResponse)
                : new List<HouseResponseDto>();
        }

        public async Task<HouseResponseDto?> GetByIdAsync(Guid id)
        {
            var house = await _houseRepository.GetByIdAsync(id);
            return house == null ? null : MapToResponse(house);
        }

        public async Task<HouseResponseDto> CreateAsync(Guid userId, HouseRequestDto dto)
        {
            var now = DateTime.UtcNow;
            var house = new House
            {
                UserId = userId,
                Name = dto.Name,
                CreatedAt = now,
                UpdatedAt = null
            };

            await _houseRepository.AddAsync(house);
            await _houseRepository.SaveAsync();
            return MapToResponse(house);
        }

        public async Task<HouseResponseDto?> UpdateAsync(Guid id, HouseRequestDto dto)
        {
            var house = await _houseRepository.GetByIdAsync(id);
            if (house == null) return null;

            house.Name = dto.Name;
            house.UpdatedAt = DateTime.UtcNow;

            await _houseRepository.UpdateAsync(house);
            await _houseRepository.SaveAsync();

            return MapToResponse(house);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var house = await _houseRepository.GetByIdAsync(id);
            if (house == null) return false;

            await _houseRepository.DeleteAsync(house);
            await _houseRepository.SaveAsync();
            return true;
        }

        private HouseResponseDto MapToResponse(House house)
        {
            return new HouseResponseDto
            {
                HouseId = house.HouseId,
                UserId = house.UserId,
                Name = house.Name,
                CreatedAt = house.CreatedAt,
                UpdatedAt = house.UpdatedAt
            };
        }
    }
}
