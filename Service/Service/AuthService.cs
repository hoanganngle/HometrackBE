using BusinessObject.DTO.Auth;
using BusinessObject.DTO.Email;
using BusinessObject.DTO.House;
using BusinessObject.Models;
using Org.BouncyCastle.Ocsp;
using Repo.IRepository;
using Repo.Repository;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _usersRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly JwtService _jwtService;
        private readonly IEmailService _mailService;
        private readonly ISubscriptionRepository _subscriptionRepository;
        public AuthService(IUserRepository users, IRoleRepository roleRepository, JwtService jwtService, IEmailService emailService, ISubscriptionRepository subscriptionRepository)
        {
            _usersRepository = users;
            _roleRepository = roleRepository;
            _jwtService = jwtService;   
            _mailService = emailService;
            _subscriptionRepository = subscriptionRepository;
        }

        public async Task<ApiResult<UserResponse>> RegisterAsync(RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username))
                return ApiResult<UserResponse>.Fail("Username là bắt buộc.");
            if (string.IsNullOrWhiteSpace(req.Email))
                return ApiResult<UserResponse>.Fail("Email là bắt buộc.");
            /*if (string.IsNullOrWhiteSpace(req.Password))
                return ApiResult<UserResponse>.Fail("Password là bắt buộc.");*/

            if (await _usersRepository.EmailExistsAsync(req.Email.Trim()))
                return ApiResult<UserResponse>.Fail("Email đã tồn tại.");
            if (await _usersRepository.UsernameExistsAsync(req.Username.Trim()))
                return ApiResult<UserResponse>.Fail("Username đã tồn tại.");
            var user = new User
            {
                Username = req.Username.Trim(),
                Email = req.Email.Trim(),
                Password = "As@123456",             
                RoleId = req.RoleId,                         
                PictureProfile = req.PictureProfile,
                DateOfBirth = req.DateOfBirth ?? default,
                Phone = req.Phone,
                Status = false,       
                IsPremium =  false,
                IsEmailVerified =  false,
                OtpGeneratedAt =  DateTime.Now
            };

            await _usersRepository.AddAsync(user);
            await _usersRepository.SaveChangesAsync();

            await _mailService.SendEmailRegisterAccountAsync(
                        user.Email,
                        "Create Account Successfully!",
                        user.Username,
                        user.Password);
            var sendOtpEmailRequest = new SendOtpEmailRequest
            {
                Email = user.Email,
                UserName = user.Username,
            };
            await _mailService.SendEmailAsync(sendOtpEmailRequest);
            return ApiResult<UserResponse>.Ok(ToResponse(user));
            
        }

        public async Task<ApiResult<LoginResult>> LoginAsync(LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return ApiResult<LoginResult>.Fail("Email và Password là bắt buộc.");

            var user = await _usersRepository.GetByEmailAsync(req.Email.Trim());
            if (user == null)
                return ApiResult<LoginResult>.Fail("Sai email hoặc mật khẩu.");

            // plaintext theo yêu cầu
            if (!string.Equals(user.Password, req.Password))
                return ApiResult<LoginResult>.Fail("Sai email hoặc mật khẩu.");

            if (!(user.Status ?? false))
                return ApiResult<LoginResult>.Fail("Tài khoản đang bị khoá.");

            // ✅ Sinh JWT ngay tại service (controller không cần đụng repo)
            var token = await _jwtService.GenerateJwtTokenAsync(user, user.RoleId);

            var payload = new LoginResult
            {
                Token = token,
                Username = user.Username,
                RoleId = user.RoleId,
                userId = user.UserId,
                PictureProfile = user.PictureProfile,
                DateOfBirth = user.DateOfBirth,
                Phone = user.Phone,
                Status = user.Status,
                IsPremium = user.IsPremium,
                IsEmailVerified = user.IsEmailVerified,
                OtpGeneratedAt = user.OtpGeneratedAt
    };

            return ApiResult<LoginResult>.Ok(payload);
        }

        private static UserResponse ToResponse(User u) => new()
        {
            UserId = u.UserId,
            Username = u.Username,
            Email = u.Email,
            RoleId = u.RoleId,
            PictureProfile = u.PictureProfile,
            DateOfBirth = (u.DateOfBirth == default) ? null : u.DateOfBirth,
            Phone = u.Phone,
            Status = u.Status ?? true,
            IsPremium = u.IsPremium ?? false,
            IsEmailVerified = u.IsEmailVerified ?? false
        };

        public async Task AddAsync(Role role)
        {
            if (role == null) throw new ArgumentNullException(nameof(role));
            if (string.IsNullOrWhiteSpace(role.RoleName))
                throw new ArgumentException("Role.Name là bắt buộc.", nameof(role));

            role.RoleName = role.RoleName.Trim();

            if (await _roleRepository.ExistsByNameAsync(role.RoleName))
                throw new InvalidOperationException("Role name đã tồn tại.");

            await _roleRepository.AddAsync(role);          
            await _usersRepository.SaveChangesAsync();        
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _roleRepository.GetAllAsync();
        }

        public async Task<UserDto> GetUserByIdAsync(Guid userId)
        {
            // Lấy thông tin người dùng từ repository
            var user = await _usersRepository.GetUserByUserID(userId);

            // Nếu không tìm thấy người dùng, trả về null hoặc bạn có thể ném một exception
            if (user == null)
            {
                return null;
            }

            var subScription = await _subscriptionRepository.GetCurrentByUserAsync(userId);
            /*if (subScription == null)
            {
                return null;
            }*/


            var userDto = new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                RoleId = user.RoleId,
                PictureProfile = user.PictureProfile,
                DateOfBirth = user.DateOfBirth,
                Phone = user.Phone,
                Status = user.Status,
                IsPremium = user.IsPremium,
                IsEmailVerified = user.IsEmailVerified,
                PlanId = subScription?.PlanId,
                Houses = user.Houses.Select(house => new HouseResponseDto
                {
                    HouseId = house.HouseId,
                    UserId = house.UserId,
                    Name = house.Name,
                    CreatedAt = house.CreatedAt,
                    UpdatedAt = house.UpdatedAt,
                    Image = house.Image,
                    Address = house.Address,
                }).ToList() // Ánh xạ danh sách Houses thành HouseResponseDto
            };

            return userDto;
        }


        public async Task<bool> SetStatusAsync(Guid userId, CancellationToken ct = default)
        {
            

            var user = await _usersRepository.GetUserByUserID(userId);
            if (user == null) return false;
            if (user.Status != true && user.Status != false) throw new ArgumentOutOfRangeException(nameof(user.Status));
            if (user.Status == true)
            {
                user.Status = false;
            }
            else
            {
                user.Status = true;
            }
                
            await _usersRepository.SaveChangesAsync();
            return true;
        }
        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _usersRepository.GetAllAsync();

            // Map entity -> DTO
            var result = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                Username = u.Username,
                Email = u.Email,
                RoleId = u.RoleId,
                RoleName = u.Role != null ? u.Role.RoleName : null, // giả sử Role có property Name
                PictureProfile = u.PictureProfile,
                DateOfBirth = u.DateOfBirth,
                Phone = u.Phone,
                Status = u.Status,
                IsPremium = u.IsPremium,
                IsEmailVerified = u.IsEmailVerified
            }).ToList();

            return result;
        }
    }
}
