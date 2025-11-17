using BusinessObject.DTO.Floor;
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
    public class FloorService : IFloorService
    {
        private readonly IFloorRepository _floorRepository;

        public FloorService(IFloorRepository floorRepository)
        {
            _floorRepository = floorRepository;
        }

        public async Task<IEnumerable<FloorResponseDto>> GetByHouseIdAsync(Guid houseId)
        {
            var floors = await _floorRepository.GetByHouseIdAsync(houseId);
            // ✅ Trả mảng rỗng nếu không có
            return floors.Any()
                ? floors.Select(MapToResponse)
                : new List<FloorResponseDto>();
        }

        public async Task<FloorResponseDto?> GetByIdAsync(Guid id)
        {
            var floor = await _floorRepository.GetByIdAsync(id);
            return floor == null ? null : MapToResponse(floor);
        }

        public async Task<FloorResponseDto> CreateAsync(Guid houseId, FloorRequestDto dto)
        {
            var now = DateTime.UtcNow;
            var floor = new Floor
            {
                HouseId = houseId,
                Level = dto.Level,
                Name = dto.Name,
                CreatedAt = now,
                UpdatedAt = null // ✅ để null khi mới tạo
            };

            await _floorRepository.AddAsync(floor);
            await _floorRepository.SaveAsync();

            return MapToResponse(floor);
        }

        public async Task<FloorResponseDto?> UpdateAsync(Guid id, FloorRequestDto dto)
        {
            var floor = await _floorRepository.GetByIdAsync(id);
            if (floor == null) return null;

            floor.Level = dto.Level;
            floor.Name = dto.Name;
            floor.UpdatedAt = DateTime.UtcNow;

            await _floorRepository.UpdateAsync(floor);
            await _floorRepository.SaveAsync();

            return MapToResponse(floor);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var floor = await _floorRepository.GetByIdAsync(id);
            if (floor == null) return false;

            await _floorRepository.DeleteAsync(floor);
            await _floorRepository.SaveAsync();
            return true;
        }

        private FloorResponseDto MapToResponse(Floor floor)
        {
            return new FloorResponseDto
            {
                FloorId = floor.FloorId,
                HouseId = floor.HouseId,
                Level = floor.Level,
                Name = floor.Name,
                CreatedAt = floor.CreatedAt,
                UpdatedAt = floor.UpdatedAt
            };
        }
    }
}
