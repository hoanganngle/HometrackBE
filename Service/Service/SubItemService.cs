using BusinessObject.DTO.RoomItem;
using BusinessObject.DTO.SubItem;
using BusinessObject.Models;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using DataAccess;
using Microsoft.EntityFrameworkCore;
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
    public class SubItemService : ISubItemService
    {
        private readonly ISubItemRepository _repo;
        private readonly IConfiguration _configuration;

        public SubItemService(ISubItemRepository repo, IConfiguration configuration)
        {
            _repo = repo;
            _configuration = configuration;
        }

        private static SubItemDto Map(SubItem e) => new SubItemDto
        {
            SubItemId = e.SubItemId,
            SubItemType = e.SubItemType,
            Name = e.Name,
            ImageUrl = e.ImageUrl,
            SortOrder = e.SortOrder,
            Color = e.Color,
            Description = e.Description
        };

        public async Task<List<SubItemDto>> GetAllAsync(string? subItemType = null)
        {
            List<SubItem> list;
            if (!string.IsNullOrWhiteSpace(subItemType))
                list = await _repo.GetByTypeAsync(subItemType);
            else
                list = await _repo.GetAllAsync();

            return list.Select(Map).ToList();
        }

        public async Task<SubItemDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : Map(entity);
        }

        public async Task<SubItemDto> CreateAsync(CreateSubItemRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SubItemType))
                throw new ArgumentException("SubItemType is required", nameof(request.SubItemType));
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Name is required", nameof(request.Name));

            // Upload ảnh lên Cloudinary và lấy URL (nếu có ảnh)
            string? imageUrl = null;
            if (request.ImageUrl != null)
            {
                var cloudinaryConfig = _configuration.GetSection("Cloudinary");

                var account = new Account(
                    cloudinaryConfig["CloudName"],
                    cloudinaryConfig["ApiKey"],
                    cloudinaryConfig["ApiSecret"]
                );

                var cloudinary = new Cloudinary(account);

                using (var stream = request.ImageUrl.OpenReadStream())
                {
                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(request.ImageUrl.FileName, stream),
                        Folder = "subitems", // Folder trên Cloudinary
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
                        throw new Exception($"Upload image to Cloudinary failed: {uploadResult.Error?.Message}");
                    }
                }
            }

            var entity = new SubItem
            {
                SubItemType = request.SubItemType.Trim(),
                Name = request.Name.Trim(),
                ImageUrl = imageUrl,
                SortOrder = request.SortOrder,
                Color = request.Color,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.AddAsync(entity);
            return Map(entity);
        }

        public async Task<SubItemDto?> UpdateAsync(Guid id, UpdateSubItemRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;

            if (!string.IsNullOrWhiteSpace(request.SubItemType))
                entity.SubItemType = request.SubItemType.Trim();
            if (!string.IsNullOrWhiteSpace(request.Name))
                entity.Name = request.Name.Trim();
            if (request.ImageUrl != null)
                entity.ImageUrl = request.ImageUrl;
            if (request.SortOrder.HasValue)
                entity.SortOrder = request.SortOrder;
            if (request.Color != null)
                entity.Color = request.Color;
            if (request.Description != null)
                entity.Description = request.Description;

            entity.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity);
            return Map(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            var inUse = await _repo.IsInUseAsync(id);
            if (inUse)
                throw new InvalidOperationException("SubItem đang được dùng trong room, không thể xoá.");

            await _repo.DeleteAsync(entity);
            return true;
        }
    }


}
