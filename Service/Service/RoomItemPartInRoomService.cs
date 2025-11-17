using BusinessObject.DTO.RoomItemPartInRoom;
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
    public class RoomItemPartInRoomService : IRoomItemPartInRoomService
    {
        private readonly IRoomItemPartInRoomRepository _repo;
        private readonly IRoomItemInRoomRepository _rirRepo;
        private readonly IRoomItemPartRepository _partRepo;

        public RoomItemPartInRoomService(
        IRoomItemInRoomRepository rirRepo,
        IRoomItemPartRepository partRepo,
        IRoomItemPartInRoomRepository pirRepo)
        {
            _rirRepo = rirRepo;
            _partRepo = partRepo;
            _repo = pirRepo;
        }

        private static RoomItemPartInRoomDto Map(RoomItemPartInRoom e) => new RoomItemPartInRoomDto
        {
            //RoomItemPartInRoomId = e.RoomItemPartInRoomId,
            RoomItemInRoomId = e.RoomItemInRoomId,
            RoomItemPartId = e.RoomItemPartId,
            Name = e.Name,
            SubName = e.SubName,
            State = e.State
        };
        private static RoomItemPartInRoomDtoReponse Map2(RoomItemPartInRoom e) => new RoomItemPartInRoomDtoReponse
        {
            //RoomItemPartInRoomId = e.RoomItemPartInRoomId,
            RoomItemInRoomId = e.RoomItemInRoomId,
            RoomItemPartId = e.RoomItemPartId,
            Name = e.Name,
            SubName = e.SubName,
            State = e.State
        };

        public async Task<List<RoomItemPartInRoomDtoReponse>> GetByRoomItemInRoomAsync(Guid roomItemInRoomId)
        {
            var list = await _repo.GetByRoomItemInRoomAsync(roomItemInRoomId);
            return list.Select(Map2).ToList();
        }

        public async Task<RoomItemPartInRoomDto?> GetByIdAsync(Guid id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e == null ? null : Map(e);
        }

        public async Task<RoomItemPartInRoomDto?> UpdateAsync(Guid id, UpdateRoomItemPartInRoomRequest request)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;

            if (!string.IsNullOrWhiteSpace(request.Name))
                e.Name = request.Name.Trim();
            if (request.SubName != null) e.SubName = request.SubName;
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

        public async Task<RoomItemPartInRoomDto> CreateAsync(CreateRoomItemPartInRoomRequest req)
        {
            // 1. Kiểm tra RoomItemInRoom tồn tại
            var rir = await _rirRepo.GetByIdAsync(req.RoomItemInRoomId);
            if (rir == null)
                throw new ArgumentException("RoomItemInRoom không tồn tại.", nameof(req.RoomItemInRoomId));

            // 2. Kiểm tra RoomItemPart template tồn tại
            var tpl = await _partRepo.GetByIdAsync(req.RoomItemPartId);
            if (tpl == null)
                throw new ArgumentException("RoomItemPart không tồn tại.", nameof(req.RoomItemPartId));

            // (optional) đảm bảo Part thuộc đúng RoomItem
            if (tpl.RoomItemId != rir.RoomItemId)
                throw new InvalidOperationException("RoomItemPart không thuộc RoomItem của RoomItemInRoom này.");

            var now = DateTime.UtcNow;

            // 3. Tạo entity instance
            var entity = new RoomItemPartInRoom
            {
                RoomItemInRoomId = req.RoomItemInRoomId,
                RoomItemPartId = req.RoomItemPartId,
                Name = string.IsNullOrWhiteSpace(req.Name) ? tpl.Name : req.Name.Trim(),
                SubName = string.IsNullOrWhiteSpace(req.SubName) ? tpl.SubName : req.SubName.Trim(),
                State = req.State,
                CreatedAt = now,
                UpdatedAt = now
            };

            // 4. Lưu DB – dùng luôn AddRangeAsync (1 phần tử)
            await _repo.AddRangeAsync(new[] { entity });

            return new RoomItemPartInRoomDto
            {
                //RoomItemPartInRoomId = entity.RoomItemPartInRoomId,
                RoomItemInRoomId = entity.RoomItemInRoomId,
                RoomItemPartId = entity.RoomItemPartId,
                Name = entity.Name,
                SubName = entity.SubName,
                State = entity.State
            };
        }

    }

}
