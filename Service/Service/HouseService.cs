using BusinessObject.DTO.House;
using BusinessObject.Models;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Configuration;
using Repo.IRepository;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Service.Service
{
    public class HouseService : IHouseService
    {
        private readonly IHouseRepository _houseRepository;
        private readonly IConfiguration _configuration;

        public HouseService(IHouseRepository houseRepository, IConfiguration configuration)
        {
            _houseRepository = houseRepository;
            _configuration = configuration;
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

            var cloudinaryConfig = _configuration.GetSection("Cloudinary");

            var account = new Account(
                cloudinaryConfig["CloudName"],
                cloudinaryConfig["ApiKey"],
                cloudinaryConfig["ApiSecret"]
            );

            var cloudinary = new Cloudinary(account);

            // Upload ảnh lên Cloudinary và lấy URL
            string? imageUrl = null;
            if (dto.Images != null && dto.Images.Length > 0)
            {
                using (var stream = dto.Images.OpenReadStream())
                {
                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(dto.Images.FileName, stream),
                        Folder = "houses", // Folder trên Cloudinary
                        Transformation = new Transformation()
                            .Width(1024).Height(1024).Crop("limit").Quality(80) // Resize và giảm chất lượng ảnh
                    };

                    var uploadResult = await cloudinary.UploadAsync(uploadParams);

                    if (uploadResult.StatusCode == HttpStatusCode.OK)
                    {
                        imageUrl = uploadResult.SecureUrl?.ToString();
                    }
                    else
                    {
                        // Tùy bạn xử lý: throw exception hoặc log lỗi
                        throw new Exception($"Upload image to Cloudinary failed: {uploadResult.Error?.Message}");
                    }
                }
            }

            var house = new House
            {
                UserId = userId,
                Name = dto.Name,
                CreatedAt = now,
                UpdatedAt = null,
                Image = imageUrl,      
                Address = dto.Address,
            };

            await _houseRepository.AddAsync(house);
            await _houseRepository.SaveAsync();

            return MapToResponse(house);
        }


        public async Task<HouseResponseDto?> UpdateAsync(Guid id, HouseRequestDto dto)
        {

            var house = await _houseRepository.GetByIdAsync(id);
            if (house == null) return null;

            var cloudinaryConfig = _configuration.GetSection("Cloudinary");

            var account = new Account(
                cloudinaryConfig["CloudName"],
                cloudinaryConfig["ApiKey"],
                cloudinaryConfig["ApiSecret"]
            );

            var cloudinary = new Cloudinary(account);

            // Upload ảnh lên Cloudinary và lấy URL
            string? imageUrl = null;
            if (dto.Images != null && dto.Images.Length > 0)
            {
                using (var stream = dto.Images.OpenReadStream())
                {
                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(dto.Images.FileName, stream),
                        Folder = "houses", // Folder trên Cloudinary
                        Transformation = new Transformation()
                            .Width(1024).Height(1024).Crop("limit").Quality(80) // Resize và giảm chất lượng ảnh
                    };

                    var uploadResult = await cloudinary.UploadAsync(uploadParams);

                    if (uploadResult.StatusCode == HttpStatusCode.OK)
                    {
                        imageUrl = uploadResult.SecureUrl?.ToString();
                    }
                    else
                    {
                        // Tùy bạn xử lý: throw exception hoặc log lỗi
                        throw new Exception($"Upload image to Cloudinary failed: {uploadResult.Error?.Message}");
                    }
                }
            }

            house.Image = imageUrl;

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
                UpdatedAt = house.UpdatedAt,
                Image = house.Image,
                Address = house.Address,
            };
        }
    }
}
