using BusinessObject.DTO.SubItemInRoom;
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
    public class SubItemInRoomService : ISubItemInRoomService
    {
        private readonly ISubItemInRoomRepository _repo;
        private readonly ISubItemRepository _subItemRepo;
        private readonly IRoomItemPartInRoomRepository _partInRoomRepo;

        public SubItemInRoomService(
            ISubItemInRoomRepository repo,
            ISubItemRepository subItemRepo,
            IRoomItemPartInRoomRepository partInRoomRepo)
        {
            _repo = repo;
            _subItemRepo = subItemRepo;
            _partInRoomRepo = partInRoomRepo;
        }

        private static SubItemInRoomDto Map(SubItemInRoom e) => new SubItemInRoomDto
        {
            SubItemInRoomId = e.SubItemInRoomId,
            RoomItemPartInRoomId = e.RoomItemPartInRoomId,
            SubItemId = e.SubItemId,
            Name = e.Name,
            ImageUrl = e.ImageUrl,
            Color = e.Color,
            State = e.State
        };

        public async Task<List<SubItemInRoomDto>> GetByPartAsync(Guid roomItemPartInRoomId)
        {
            var list = await _repo.GetByPartAsync(roomItemPartInRoomId);
            return list.Select(Map).ToList();
        }

        public async Task<SubItemInRoomDto?> GetByIdAsync(Guid id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e == null ? null : Map(e);
        }

        public async Task<SubItemInRoomDto> CreateAsync(CreateSubItemInRoomRequest request)
        {
            // validate PartInRoom
            var part = await _partInRoomRepo.GetByIdAsync(request.RoomItemPartInRoomId);
            if (part == null)
                throw new ArgumentException("RoomItemPartInRoom not found", nameof(request.RoomItemPartInRoomId));

            // validate SubItem template
            var subItem = await _subItemRepo.GetByIdAsync(request.SubItemId);
            if (subItem == null)
                throw new ArgumentException("SubItem not found", nameof(request.SubItemId));

            // tránh trùng 1 template trong 1 part
            var exists = await _repo.ExistsForPartAsync(request.RoomItemPartInRoomId, request.SubItemId);
            if (exists)
                throw new InvalidOperationException("SubItem đã tồn tại trong part này.");

            var e = new SubItemInRoom
            {
                RoomItemPartInRoomId = request.RoomItemPartInRoomId,
                SubItemId = request.SubItemId,
                Name = subItem.Name,
                ImageUrl = subItem.ImageUrl,
                Color = request.Color ?? subItem.Color,
                State = request.State,
                CreatedAt = DateTime.UtcNow
            };

            e = await _repo.AddAsync(e);
            return Map(e);
        }

        public async Task<SubItemInRoomDto?> UpdateAsync(Guid id, UpdateSubItemInRoomRequest request)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;

            if (request.Color != null) e.Color = request.Color;
            if (request.State != null) e.State = request.State;
            e.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(e);
            return Map(e);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return false;

            await _repo.DeleteAsync(e);
            return true;
        }
    }

}
